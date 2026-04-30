using PlayniteWebsocket.Core.Commands.GameInfo;
using PlayniteWebsocket.Plugin.Websocket.Commands;

public class GameInfoCommandHandler : PlayniteCommandHandler<GameInfoRequest, GameInfoResponse>
{
    public override GameInfoResponse Handle(GameInfoRequest request, RequestContext context)
    {
        var game = context.Api.Database.Games.Get(request.GameId);

        if (game == null) return null;

        return new GameInfoResponse
        {
            Id = game.Id,
            GameId = game.GameId,
            Name = game.Name,
            IsInstalled = game.IsInstalled,
            IsRunning = game.IsRunning,
            Source = game.Source?.Name
        };
    }
}