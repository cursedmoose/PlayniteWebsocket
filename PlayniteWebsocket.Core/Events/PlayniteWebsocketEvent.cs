namespace PlayniteWebsocket.Core.Events
{
    public class PlayniteWebsocketEvent<T>
    {
        public string Type { get; set; }
        public T Data { get; set; }
        public long Timestamp { get; set; }
    }
}
