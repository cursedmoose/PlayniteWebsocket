
using System.Text.Json;

namespace PlayniteWebsocket.Core.Commands
{
    public class PlayniteWebsocketCommand
    {
        public string Type { get; set; } = PlayniteCommandTypes.Command;
        public string Name { get; set; }
        public JsonElement Data { get; set; }
        public string RequestId { get; set; }
    }
}
