using PlayniteWebsocket.Core.Commands;
using PlayniteWebsocket.Core.Commands.GameInfo;
using PlayniteWebsocket.Core.Commands.SearchGames;
using PlayniteWebsocket.Plugin.Websocket.Commands.Handlers;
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
            },
            [CommandTypes.SearchGames] = new CommandDefinition
            {
                Name = CommandTypes.SearchGames,
                RequestType = typeof(SearchGamesRequest),
                ResponseType = typeof(SearchGamesResponse),
                HandlerType = typeof(SearchGamesCommandHandler)
            }
        };
    }
}
