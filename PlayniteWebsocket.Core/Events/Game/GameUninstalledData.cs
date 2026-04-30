namespace PlayniteWebsocket.Core.Events.Game
{
    public class GameUninstalledData
    {
        public Guid Id { get; set; }
        public string GameId { get; set; }
        public string GameName { get; set; }
    }
}
