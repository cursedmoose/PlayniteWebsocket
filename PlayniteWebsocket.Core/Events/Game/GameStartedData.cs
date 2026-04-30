namespace PlayniteWebsocket.Core.Events.Game
{
    public class GameStartedData
    {
        public Guid Id { get; set; }
        public string GameId { get; set; }
        public string GameName { get; set; }
    }
}
