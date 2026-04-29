using Fleck;
using Playnite.SDK;
using PlayniteWebsocket.Core.Commands;
using PlayniteWebsocket.Core.Commands.GameInfo;
using PlayniteWebsocket.Core.Events;
using PlayniteWebsocket.Plugin.Websocket.Commands;
using System;
using System.Text.Json;

namespace PlayniteWebsocket.Plugin.Commands
{
    public class GameInfoCommandHandler : IPlayniteCommandHandler
    {
        private static readonly ILogger logger = LogManager.GetLogger();

        public string Name => PlayniteCommandTypes.GameInfo;


        public void Handle(IWebSocketConnection socket, PlayniteWebsocketCommand command, RequestContext context)
        {
            try
            {
                var request = JsonSerializer.Deserialize<GameInfoRequest>(
                    command.Data.GetRawText(),
                    context.JsonOptions);

                if (request == null)
                    return;

                var game = context.Api.Database.Games.Get(request.GameId);

                if (game == null)
                    return;

                var responseData = new GameInfoResponse
                {
                    GameId = game.Id,
                    Name = game.Name,
                    IsInstalled = game.IsInstalled,
                    IsRunning = game.IsRunning,
                    Source = game.Source?.Name
                };

                var response = new PlayniteWebsocketEvent<GameInfoResponse>
                {
                    Type = "GameInfoResult",
                    Data = responseData,
                    Timestamp = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
                };

                var json = JsonSerializer.Serialize(response, context.JsonOptions);
                socket.Send(json);
            }
            catch (Exception ex)
            {
                logger.Error(ex, "GameInfo handler failed");
            }
        }
    }
}