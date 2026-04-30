using Newtonsoft.Json;

namespace PlayniteWebsocket.Client.Events
{
    public class PlayniteEventHandler<T>(Action<T>? handler, JsonSerializerSettings settings) : IEventHandler
    {
        private readonly Action<T>? _handler = handler;
        private readonly JsonSerializerSettings _settings = settings;

        public void Handle(string json)
        {
            var data = JsonConvert.DeserializeObject<T>(json, _settings);
            if (data != null)
                _handler?.Invoke(data);
        }
    }
}
