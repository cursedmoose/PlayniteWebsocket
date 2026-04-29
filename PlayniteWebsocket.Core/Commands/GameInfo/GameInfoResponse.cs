namespace PlayniteWebsocket.Core.Commands.GameInfo
{
    public class GameInfoResponse
    {
        public Guid GameId { get; set; }
        public string Name { get; set; }
        public bool IsInstalled { get; set; }
        public bool IsRunning { get; set; }
        public string Source { get; set; }
    }
}
