namespace PlayniteWebsocket.Core
{
    public class PlayniteWebsocketMessage
    {
        public PlayniteWebsocketMessageType Type { get; set; }
        public string Name { get; set; }
        public string RequestId { get; set; }
        public object Data { get; set; }
    }
}
