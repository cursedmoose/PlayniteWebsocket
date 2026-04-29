using Fleck;
using PlayniteWebsocket.Core.Commands;

namespace PlayniteWebsocket.Plugin.Websocket.Commands
{
    public interface IPlayniteCommandHandler
    {
        string Name { get; }

        void Handle(IWebSocketConnection socket, PlayniteWebsocketCommand command, RequestContext context);
    }
}
