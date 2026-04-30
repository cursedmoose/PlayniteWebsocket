using PlayniteWebsocket.Core.Commands;
using PlayniteWebsocket.Core.Commands.GameInfo;
using System.Collections.Generic;

namespace PlayniteWebsocket.Plugin.Websocket.Commands
{
    internal static class CommandRegistry
    {
        public static readonly Dictionary<string, CommandDefinition> Commands = new Dictionary<string, CommandDefinition>
        {
            [CommandTypes.GameInfo] = new CommandDefinition
            {
                Name = CommandTypes.GameInfo,
                RequestType = typeof(GameInfoRequest),
                ResponseType = typeof(GameInfoResponse),
                HandlerType = typeof(GameInfoCommandHandler)
            }
        };
    }
}
