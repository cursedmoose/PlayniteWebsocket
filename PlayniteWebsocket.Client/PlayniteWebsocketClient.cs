using PlayniteWebsocket.Core;
using PlayniteWebsocket.Core.Commands.GameInfo;
using PlayniteWebsocket.Core.Events;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace PlayniteWebsocket.Client
{
    public class PlayniteWebsocketClient
    {
        private readonly Uri _uri;
        private readonly ClientWebSocket _ws;
        private readonly CancellationTokenSource _cts;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private readonly Dictionary<string, Action<JsonElement>> _eventHandlers;
        private readonly Dictionary<string, TaskCompletionSource<PlayniteWebsocketMessage>> _pending = [];

        public event Action<PlayniteWebsocketEvent<GameStartedData>>? GameStarted;
        public event Action<PlayniteWebsocketEvent<GameStoppedData>>? GameStopped;

        public event Action? Connected;
        public event Action? Disconnected;

        public PlayniteWebsocketClient(string url)
        {
            _uri = new Uri(url);

            _eventHandlers = new Dictionary<string, Action<JsonElement>>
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
                _cts?.Cancel();

                if (_ws != null && _ws.State == WebSocketState.Open)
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

            try
            {
                while (_ws.State == WebSocketState.Open)
                {
                    var result = await _ws.ReceiveAsync(buffer, _cts.Token);

                    if (result.MessageType == WebSocketMessageType.Close)
                        break;

                    var msg = Encoding.UTF8.GetString(buffer, 0, result.Count);

                    HandleMessage(msg);
                }
            }
            catch { }

            Disconnected?.Invoke();
        }

        private void HandleMessage(string json)
        {
            var message = JsonSerializer.Deserialize<PlayniteWebsocketMessage>(json, _jsonOptions);

            if (message == null)
                return;

            if (message.Type == PlayniteWebsocketMessageType.Response)
            {
                if (_pending.TryGetValue(message.RequestId, out var tcs))
                {
                    _pending.Remove(message.RequestId);
                    tcs.SetResult(message);
                }
                return;
            }

            if (message.Type == PlayniteWebsocketMessageType.Event)
            {
                if (_eventHandlers.TryGetValue(message.Name, out var handler))
                {
                    handler(message.Data);
                }
            }
        }

        private void HandleGameStarted(JsonElement root)
        {
            var evt = JsonSerializer.Deserialize<PlayniteWebsocketEvent<GameStartedData>>(
                root.GetRawText(),
                _jsonOptions);

            if (evt != null)
                GameStarted?.Invoke(evt);
        }

        private void HandleGameStopped(JsonElement root)
        {
            var evt = JsonSerializer.Deserialize<PlayniteWebsocketEvent<GameStoppedData>>(
                root.GetRawText(),
                _jsonOptions);

            if (evt != null)
                GameStopped?.Invoke(evt);
        }

        public Task<TResponse> Send<TRequest, TResponse>(string name, TRequest data)
        {
            var requestId = Guid.NewGuid().ToString();

            var tcs = new TaskCompletionSource<PlayniteWebsocketMessage>();
            _pending[requestId] = tcs;

            var message = new PlayniteWebsocketMessage
            {
                Type = PlayniteWebsocketMessageType.Request,
                Name = name,
                RequestId = requestId,
                Data = JsonSerializer.SerializeToElement(data, _jsonOptions)
            };

            var json = JsonSerializer.Serialize(message, _jsonOptions);
            var bytes = Encoding.UTF8.GetBytes(json);

            _ws.SendAsync(bytes, WebSocketMessageType.Text, true, CancellationToken.None);

            return AwaitResponse<TResponse>(tcs);
        }

        private async Task<TResponse> AwaitResponse<TResponse>(TaskCompletionSource<PlayniteWebsocketMessage> tcs)
        {
            var msg = await tcs.Task;
            return msg.Data.Deserialize<TResponse>(_jsonOptions)!;
        }

        public async Task<GameInfoResponse> GetGameInfo(Guid gameId)
        {
            return await Send<GameInfoRequest, GameInfoResponse>(
                "GameInfo",
                new GameInfoRequest { GameId = gameId }
            );
        }
    }
}