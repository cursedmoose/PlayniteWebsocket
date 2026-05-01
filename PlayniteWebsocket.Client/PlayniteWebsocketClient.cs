using Newtonsoft.Json;
using PlayniteWebsocket.Client.Events;
using PlayniteWebsocket.Core;
using PlayniteWebsocket.Core.Commands;
using PlayniteWebsocket.Core.Commands.GameInfo;
using PlayniteWebsocket.Core.Commands.SearchGames;
using PlayniteWebsocket.Core.Events;
using PlayniteWebsocket.Core.Events.Game;
using System.Net.WebSockets;
using System.Text;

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

        private readonly Dictionary<string, IEventHandler> _eventHandlers;

        private readonly Dictionary<string, TaskCompletionSource<string>> _pending = [];

        public event Action<GameInstalledData> GameInstalled;
        public event Action<GameUninstalledData> GameUninstalled;
        public event Action<GameSelectedData> GameSelected;
        public event Action<GameStartingData> GameStarting;
        public event Action<GameStartedData> GameStarted;
        public event Action<GameStoppedData> GameStopped;

        public event Action? Connected;
        public event Action? Disconnected;

        public WebSocketState Status => _ws.State;

        public PlayniteWebsocketClient(string url)
        {
            _uri = new Uri(url);
            _cts = new CancellationTokenSource();
            _ws = new ClientWebSocket();

            _eventHandlers = new()
            {
                [PlayniteWebsocketEventTypes.GameInstalled] = new PlayniteEventHandler<GameInstalledData>(GameInstalled, _jsonSettings),
                [PlayniteWebsocketEventTypes.GameUninstalled] = new PlayniteEventHandler<GameUninstalledData>(GameUninstalled, _jsonSettings),
                [PlayniteWebsocketEventTypes.GameSelected] = new PlayniteEventHandler<GameSelectedData>(GameSelected, _jsonSettings),
                [PlayniteWebsocketEventTypes.GameStarting] = new PlayniteEventHandler<GameStartingData>(GameStarting, _jsonSettings),
                [PlayniteWebsocketEventTypes.GameStarted] = new PlayniteEventHandler<GameStartedData>(GameStarted, _jsonSettings),
                [PlayniteWebsocketEventTypes.GameStopped] = new PlayniteEventHandler<GameStoppedData>(GameStopped, _jsonSettings),
            };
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
                    tcs.TrySetResult(message.Data);
                }
                else
                {
                    Console.WriteLine($"[WS] Unmatched response: {message.RequestId}");
                }
                return;
            }

            if (message.Type == PlayniteWebsocketMessageType.Event)
            {
                if (_eventHandlers.TryGetValue(message.Name, out var handler))
                {
                    handler.Handle(message.Data);
                }
            }

            Console.WriteLine($"[WS] Unknown message type: {message.Type} | Raw: {json}");
        }

        public Task<TResponse?> Send<TRequest, TResponse>(string commandType, TRequest data)
        {
            var requestId = Guid.NewGuid().ToString();

            var tcs = new TaskCompletionSource<string>();
            _pending[requestId] = tcs;

            var message = new PlayniteWebsocketMessage
            {
                Type = PlayniteWebsocketMessageType.Request,
                Name = commandType,
                RequestId = requestId,
                Data = JsonConvert.SerializeObject(data)
            };

            var json = JsonConvert.SerializeObject(message, _jsonSettings);
            var bytes = Encoding.UTF8.GetBytes(json);

            _ws.SendAsync(bytes, WebSocketMessageType.Text, true, CancellationToken.None);

            return AwaitResponse<TResponse>(tcs);
        }

        private static async Task<TResponse?> AwaitResponse<TResponse>(TaskCompletionSource<string> tcs)
        {
            var obj = await tcs.Task;

            try
            {
                return JsonConvert.DeserializeObject<TResponse>(obj);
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
                CommandTypes.GameInfo,
                new GameInfoRequest { GameId = gameId }
            );
        }

        public async Task<SearchGamesResponse?> SearchGames(SearchGamesRequest request)
        {
            return await Send<SearchGamesRequest, SearchGamesResponse>(CommandTypes.SearchGames, request);
        }

        public async Task<SearchGameItem?> GetGameInfo(string gameName)
        {
            var games = await Send<SearchGamesRequest, SearchGamesResponse>(
                CommandTypes.SearchGames,
                new SearchGamesRequest
                {
                    Name = gameName,
                });
            return games?.Games.FirstOrDefault();
        }

        public async Task<SearchGameItem?> CurrentlyPlaying()
        {
            var games = await Send<SearchGamesRequest, SearchGamesResponse>(
                CommandTypes.SearchGames,
                new SearchGamesRequest
                {
                    IsRunning = true,
                });
            return games?.Games.FirstOrDefault();
        }
    }
}