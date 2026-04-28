using PlayniteWebsocket.Core.Events;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

namespace PlayniteWebsocket.Client
{
    public class PlayniteWebsocketClient
    {
        private readonly Uri _uri;
        private ClientWebSocket _ws;
        private CancellationTokenSource _cts;

        private readonly JsonSerializerOptions _jsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        private readonly Dictionary<string, Action<JsonElement>> _handlers;

        public event Action<PlayniteWebsocketEvent<GameStartedData>> GameStarted;
        public event Action<PlayniteWebsocketEvent<GameStoppedData>> GameStopped;

        public event Action<string> RawMessage;
        public event Action Connected;
        public event Action Disconnected;

        public PlayniteWebsocketClient(string url)
        {
            _uri = new Uri(url);

            _handlers = new Dictionary<string, Action<JsonElement>>
            {
                [PlayniteWebsocketEventTypes.GameStarted] = HandleGameStarted,
                [PlayniteWebsocketEventTypes.GameStopped] = HandleGameStopped
            };
        }

        public async Task Connect()
        {
            _cts = new CancellationTokenSource();
            _ws = new ClientWebSocket();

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
            catch
            {
                // swallow for v1
            }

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

                    RawMessage?.Invoke(msg);
                    HandleMessage(msg);
                }
            }
            catch
            {
                // swallow for v1
            }

            Disconnected?.Invoke();
        }

        private void HandleMessage(string msg)
        {
            using var doc = JsonDocument.Parse(msg);
            var root = doc.RootElement;

            if (!root.TryGetProperty("Type", out var typeProp))
                return;

            var type = typeProp.GetString();

            if (_handlers.TryGetValue(type, out var handler))
            {
                handler(root);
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

        // Optional command support (can evolve later)
        public async Task SendCommand(string name, object data = null)
        {
            var payload = new
            {
                Type = "Command",
                Name = name,
                Data = data
            };

            var json = JsonSerializer.Serialize(payload, _jsonOptions);
            var bytes = Encoding.UTF8.GetBytes(json);

            await _ws.SendAsync(bytes, WebSocketMessageType.Text, true, _cts.Token);
        }
    }
}
