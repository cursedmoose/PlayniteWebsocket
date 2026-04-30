using Fleck;
using Playnite.SDK;
using PlayniteWebsocket.Core;
using PlayniteWebsocket.Core.Events;
using PlayniteWebsocket.Plugin.Websocket.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;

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
            var jsonOptions = new JsonSerializerSettings
            {
                ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver(),
                MissingMemberHandling = MissingMemberHandling.Ignore
            };

        _context = new RequestContext { Api = api, JsonOptions = jsonOptions };
            _dispatcher = new CommandDispatcher(jsonOptions);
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

                    var command = Deserialize(message);

                    if (command == null)
                        return;

                    var response = _dispatcher.Dispatch(command, _context);
                    Send(socket, response);
                };
            });
        }

        internal void Stop()
        {
            _server.Dispose();
        }

        internal void Broadcast(PlayniteWebsocketMessage message)
        {
            var json = JsonConvert.SerializeObject(message, _context.JsonOptions);
            logger.Info($"Sending to {_clients.Count} clients!");

            foreach (var client in _clients.ToList())
            {
                if (client.IsAvailable)
                {
                    client.Send(json);
                }
            }
        }
        internal void Send(IWebSocketConnection websocket, PlayniteWebsocketMessage message)
        {
            var json = JsonConvert.SerializeObject(message, _context.JsonOptions);
            websocket.Send(json);
        }

        private PlayniteWebsocketMessage WrapEvent<T>(string name, T data)
        {
            return new PlayniteWebsocketMessage
            {
                Type = PlayniteWebsocketMessageType.Event,
                Name = name,
                Data = JsonConvert.SerializeObject(data, _context.JsonOptions)
            };
        }

        internal void BroadcastEvent<T>(string name, T data)
        {
            var message = WrapEvent(name, data);
            Broadcast(message);
        }

        private string Serialize(PlayniteWebsocketMessage message)
        {
            return JsonConvert.SerializeObject(message, _context.JsonOptions);
        }

        private PlayniteWebsocketMessage Deserialize(string message)
        {
            try
            {
                return JsonConvert.DeserializeObject<PlayniteWebsocketMessage>(message, _context.JsonOptions);
            }
            catch (Exception e)
            {
                logger.Warn($"Failed to deserialize into PlayniteWebsocketMessage: {message}");
                return null;
            }
        }
    }
}
