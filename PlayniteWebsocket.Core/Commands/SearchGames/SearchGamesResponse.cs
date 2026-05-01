using PlayniteWebsocket.Core.Commands.GameInfo;

namespace PlayniteWebsocket.Core.Commands.SearchGames
{
    public class SearchGamesResponse
    {
        public List<SearchGameItem> Games { get; set; } = [];
    }

    public class SearchGameItem
    {
        public Guid Id { get; set; }
        public string GameId { get; set; }
        public string Name { get; set; }
        public bool IsInstalled { get; set; }
        public bool IsRunning { get; set; }
        public string Source { get; set; }
        public int Playtime { get; set; }
    }
}
