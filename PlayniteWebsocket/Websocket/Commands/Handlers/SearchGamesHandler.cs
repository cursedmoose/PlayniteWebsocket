using PlayniteWebsocket.Core.Commands.SearchGames;
using System.Collections.Generic;
using System.Linq;

namespace PlayniteWebsocket.Plugin.Websocket.Commands.Handlers
{
    public class SearchGamesCommandHandler
    : PlayniteCommandHandler<SearchGamesRequest, SearchGamesResponse>
    {
        public override SearchGamesResponse Handle(SearchGamesRequest request, RequestContext context)
        {
            var query = context.Api.Database.Games.AsQueryable();

            if (!string.IsNullOrEmpty(request.Name))
            {
                var name = request.Name.ToLowerInvariant();
                query = query.Where(g =>
                    g.Name != null &&
                    g.Name.ToLowerInvariant().Contains(name));
            }

            if (request.PlatformId.HasValue)
            {
                var platformId = request.PlatformId.Value;
                query = query.Where(g =>
                    g.PlatformIds != null &&
                    g.PlatformIds.Contains(platformId));
            }

            if (request.IsInstalled.HasValue)
            {
                bool installed = request.IsInstalled.Value;
                query = query.Where(g => g.IsInstalled == installed);
            }

            if (request.IsRunning.HasValue)
            {
                bool running = request.IsRunning.Value;
                query = query.Where(g => g.IsRunning == running);
            }

            if (request.MinPlaytime.HasValue)
            {
                ulong min = request.MinPlaytime.Value;
                query = query.Where(g => g.Playtime >= min);
            }

            if (request.MaxPlaytime.HasValue)
            {
                ulong max = request.MaxPlaytime.Value;
                query = query.Where(g => g.Playtime <= max);
            }

            if (!string.IsNullOrEmpty(request.SortBy))
            {
                if (request.SortBy == "Name")
                {
                    query = request.SortDescending
                        ? query.OrderByDescending(g => g.Name)
                        : query.OrderBy(g => g.Name);
                }
                else if (request.SortBy == "Playtime")
                {
                    query = request.SortDescending
                        ? query.OrderByDescending(g => g.Playtime)
                        : query.OrderBy(g => g.Playtime);
                }
                else if (request.SortBy == "LastActivity")
                {
                    query = request.SortDescending
                        ? query.OrderByDescending(g => g.LastActivity)
                        : query.OrderBy(g => g.LastActivity);
                }
            }

            if (request.Limit.HasValue)
            {
                query = query.Take(request.Limit.Value);
            }

            var result = new SearchGamesResponse
            {
                Games = new List<SearchGameItem>()
            };

            foreach (var game in query)
            {
                result.Games.Add(new SearchGameItem
                {
                    Id = game.Id,
                    GameId = game.GameId,
                    Name = game.Name,
                    Source = game.Source?.Name,
                });
            }

            return result;
        }
    }
}
