using PlayniteWebsocket.Core;
using PlayniteWebsocket.Core.Commands.GameInfo;
using PlayniteWebsocket.Core.Events;
using System.Net.WebSockets;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace PlayniteWebsocket.Client
{
    public class PlayniteWebsocketClient
    {
        private readonly Uri _uri;
        private readonly ClientWebSocket _ws;
        private readonly CancellationTokenSource _cts;

        private readonly JsonSerializerSettings _jsonSettings = new()
        {
            ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver(),
            MissingMemberHandling = MissingMemberHandling.Ignore
        };

        private readonly Dictionary<string, Action<object>> _eventHandlers;

        // FIX: must support generic response payload
        private readonly Dictionary<string, TaskCompletionSource<object>> _pending = new();

        public event Action<GameStartedData>? GameStarted;
        public event Action<GameStoppedData>? GameStopped;

        public event Action? Connected;
        public event Action? Disconnected;

        public WebSocketState Status => _ws.State;

        public PlayniteWebsocketClient(string url)
        {
            _uri = new Uri(url);

            _eventHandlers = new Dictionary<string, Action<object>>
            {
                [PlayniteWebsocketEventTypes.GameStarted] = HandleGameStarted,
                [PlayniteWebsocketEventTypes.GameStopped] = HandleGameStopped
            };

            _cts = new CancellationTokenSource();
            _ws = new ClientWebSocket();
        }

        public async Task Connect()
        {
            await _ws.ConnectAsync(_uri, _cts.Token);
            Connected?.Invoke();

            _ = Task.Run(ReceiveLoop);
        }

        public async Task Disconnect()
        {
            try
            {
                _cts.Cancel();

                if (_ws.State == WebSocketState.Open)
                {
                    await _ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "bye", CancellationToken.None);
                }
            }
            catch { }

            Disconnected?.Invoke();
        }

        private async Task ReceiveLoop()
        {
            var buffer = new byte[8192];
            var sb = new StringBuilder();

            try
            {
                while (_ws.State == WebSocketState.Open)
                {
                    WebSocketReceiveResult result;

                    do
                    {
                        result = await _ws.ReceiveAsync(buffer, _cts.Token);

                        if (result.MessageType == WebSocketMessageType.Close)
                            return;

                        sb.Append(Encoding.UTF8.GetString(buffer, 0, result.Count));

                    } while (!result.EndOfMessage);

                    var msg = sb.ToString();
                    sb.Clear();

                    HandleMessage(msg);
                }
            }
            catch { }

            Disconnected?.Invoke();
        }

        private void HandleMessage(string json)
        {
            PlayniteWebsocketMessage? message;

            try
            {
                message = JsonConvert.DeserializeObject<PlayniteWebsocketMessage>(json, _jsonSettings);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[WS] Failed to deserialize message: {ex}");
                return;
            }

            if (message == null)
            {
                Console.WriteLine($"[WS] Received null message: {json}");
                return;
            }

            if (message.Type == PlayniteWebsocketMessageType.Response)
            {
                if (_pending.TryGetValue(message.RequestId, out var tcs))
                {
                    _pending.Remove(message.RequestId);
                    tcs.TrySetResult(JObject.FromObject(message.Data));
                }
                else
                {
                    Console.WriteLine($"[WS] Unmatched response: {message.RequestId}");
                }
                return;
            }

            if (message.Type == PlayniteWebsocketMessageType.Event)
            {
                if (message.Name != null &&
                    _eventHandlers.TryGetValue(message.Name, out var handler))
                {
                    try
                    {
                        handler(message.Data);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[WS] Handler error for {message.Name}: {ex}");
                    }
                }
                else
                {
                    Console.WriteLine($"[WS] Unknown event type: {message.Name}");
                }

                return;
            }

            Console.WriteLine($"[WS] Unknown message type: {message.Type} | Raw: {json}");
        }

        private void HandleGameStarted(object evt)
        {
            var data = ((JObject)evt).ToObject<GameStartedData>();
            if (data == null) return;

            GameStarted?.Invoke(data);
        }

        private void HandleGameStopped(object evt)
        {
            var data = ((JObject)evt).ToObject<GameStoppedData>();
            if (data == null) return;

            GameStopped?.Invoke(data);
        }

        public Task<TResponse?> Send<TRequest, TResponse>(TRequest data)
        {
            var requestId = Guid.NewGuid().ToString();

            var tcs = new TaskCompletionSource<object>();
            _pending[requestId] = tcs;

            var message = new PlayniteWebsocketMessage
            {
                Type = PlayniteWebsocketMessageType.Request,
                Name = "",
                RequestId = requestId,
                Data = data
            };

            var json = JsonConvert.SerializeObject(message, _jsonSettings);
            var bytes = Encoding.UTF8.GetBytes(json);

            _ws.SendAsync(bytes, WebSocketMessageType.Text, true, CancellationToken.None);

            return AwaitResponse<TResponse>(tcs);
        }

        private async Task<TResponse?> AwaitResponse<TResponse>(TaskCompletionSource<object> tcs)
        {
            var obj = await tcs.Task;

            try
            {
                return (TResponse)obj;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[WS] Failed to deserialize response: {ex}");
                return default;
            }
        }

        public async Task<GameInfoResponse?> GetGameInfo(Guid gameId)
        {
            return await Send<GameInfoRequest, GameInfoResponse>(
                new GameInfoRequest { GameId = gameId }
            );
        }
    }
}