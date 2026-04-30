using Playnite.SDK;
using Newtonsoft.Json;

namespace PlayniteWebsocket.Plugin.Websocket.Commands
{
    public class RequestContext
    {
        public IPlayniteAPI Api { get; set; }
        public JsonSerializerSettings JsonOptions { get; set; }
    }
}
