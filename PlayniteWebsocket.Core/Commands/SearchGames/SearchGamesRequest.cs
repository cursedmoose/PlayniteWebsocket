namespace PlayniteWebsocket.Core.Commands.SearchGames
{
    public class SearchGamesRequest
    {
        public string? Name { get; set; }

        public Guid? PlatformId { get; set; }

        public bool? IsInstalled { get; set; }

        public bool? IsRunning { get; set; }

        public ulong? MinPlaytime { get; set; } // seconds

        public ulong? MaxPlaytime { get; set; }

        public int? Limit { get; set; }

        public string? SortBy { get; set; } // "Name", "Playtime", "LastActivity"

        public bool SortDescending { get; set; } = false;
    }
}
