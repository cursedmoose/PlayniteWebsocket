using Fleck;
using Playnite.SDK;
using PlayniteWebsocket.Core.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PlayniteWebsocket.Plugin.Websocket
{
    internal class PlayniteWebsocketServer
    {
        private static readonly ILogger logger = LogManager.GetLogger();
        private WebSocketServer _server;
        private readonly List<IWebSocketConnection> _clients = new List<IWebSocketConnection>();
        private JsonSerializerOptions _jsonOptions;
        private readonly int _port;
        private readonly string _host;

        internal PlayniteWebsocketServer(int port)
        {
            _port = port;
            _host = $"ws://0.0.0.0:{port}";
            _server = new WebSocketServer(_host);
            _jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
        }

        internal void Start()
        {
            _server.Start(socket =>
            {
                logger.Info($"Server running on ${_host}");

                socket.OnOpen = () =>
                {
                    _clients.Add(socket);
                    logger.Info("Client connected");
                };

                socket.OnClose = () =>
                {
                    _clients.Remove(socket);
                    logger.Info("Client disconnected");
                };

                socket.OnMessage = message =>
                {
                    logger.Info($"WS IN: {message}");
                };
            });
        }

        internal void Stop()
        {
            _server.Dispose();
        }

        internal void Broadcast<T>(PlayniteWebsocketEvent<T> evt)
        {
            var json = JsonSerializer.Serialize(evt, _jsonOptions);

            foreach (var client in _clients.ToList())
            {
                if (client.IsAvailable)
                    client.Send(json);
            }
        }
    }
}
