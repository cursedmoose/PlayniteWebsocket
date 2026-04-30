namespace PlayniteWebsocket.Core.Commands.GameInfo
{
    public class GameInfoResponse
    {
        public Guid Id { get; set; }
        public string GameId { get; set; }
        public string Name { get; set; }
        public bool IsInstalled { get; set; }
        public bool IsRunning { get; set; }
        public string Source { get; set; }
    }
}
