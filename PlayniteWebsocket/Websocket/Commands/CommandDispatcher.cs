using Fleck;
using Playnite.SDK;
using PlayniteWebsocket.Core.Commands;
using PlayniteWebsocket.Plugin.Websocket.Commands;
using System.Collections.Generic;
using System.Linq;

namespace PlayniteWebsocket.Plugin.Commands
{
    public class CommandDispatcher
    {
        private readonly Dictionary<string, IPlayniteCommandHandler> _handlers;
        private static readonly ILogger logger = LogManager.GetLogger();

        public CommandDispatcher(IEnumerable<IPlayniteCommandHandler> handlers)
        {
            _handlers = handlers.ToDictionary(h => h.Name);
        }

        public void Dispatch(IWebSocketConnection socket, PlayniteWebsocketCommand command, RequestContext context)
        {
            if (command.Type != PlayniteCommandTypes.Command)
                return;

            if (_handlers.TryGetValue(command.Name, out var handler))
            {
                handler.Handle(socket, command, context);
            }
            else
            {
                logger.Warn($"Unknown command: {command.Name}");
            }
        }
    }
}