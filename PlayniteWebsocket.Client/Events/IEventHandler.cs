namespace PlayniteWebsocket.Client.Events
{
    public interface IEventHandler
    {
        void Handle(string json);
    }
}