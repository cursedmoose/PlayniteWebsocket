using Playnite.SDK;
using System.Text.Json;

namespace PlayniteWebsocket.Plugin.Websocket.Commands
{
    public class RequestContext
    {
        public IPlayniteAPI Api { get; }
        public JsonSerializerOptions JsonOptions { get; }

        public RequestContext(IPlayniteAPI api, JsonSerializerOptions jsonOptions)
        {
            Api = api;
            JsonOptions = jsonOptions;
        }
    }
}
