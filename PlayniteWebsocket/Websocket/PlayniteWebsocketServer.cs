using Fleck;
using Playnite.SDK;
using PlayniteWebsocket.Core.Commands;
using PlayniteWebsocket.Core.Events;
using PlayniteWebsocket.Plugin.Commands;
using PlayniteWebsocket.Plugin.Websocket.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace PlayniteWebsocket.Plugin.Websocket
{
    internal class PlayniteWebsocketServer
    {
        private static readonly ILogger logger = LogManager.GetLogger();
        private WebSocketServer _server;
        private readonly List<IWebSocketConnection> _clients = new List<IWebSocketConnection>();
        private readonly CommandDispatcher _dispatcher;
        private readonly int _port;
        private readonly string _host;
        private readonly RequestContext _context;

        internal PlayniteWebsocketServer(int port, IPlayniteAPI api)
        {
            _port = port;
            _host = $"ws://0.0.0.0:{port}";
            _server = new WebSocketServer(_host);
            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            _context = new RequestContext(api, jsonOptions);

            var handlers = new List<IPlayniteCommandHandler>
            {
                new GameInfoCommandHandler()
            };

            _dispatcher = new CommandDispatcher(handlers);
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

                    try
                    {
                        var command = Deserialize(message);

                        if (command == null)
                            return;

                        _dispatcher.Dispatch(socket, command, _context);
                    }
                    catch (Exception ex)
                    {
                        logger.Error(ex, "Failed to process WS message");
                    }
                };
            });
        }

        internal void Stop()
        {
            _server.Dispose();
        }

        internal void Broadcast<T>(PlayniteWebsocketEvent<T> evt)
        {
            var json = JsonSerializer.Serialize(evt, _context.JsonOptions);

            foreach (var client in _clients.ToList())
            {
                if (client.IsAvailable)
                    client.Send(json);
            }
        }

        private PlayniteWebsocketCommand Deserialize(string json)
        {
            return JsonSerializer.Deserialize<PlayniteWebsocketCommand>(json, _context.JsonOptions);
        }
    }
}
