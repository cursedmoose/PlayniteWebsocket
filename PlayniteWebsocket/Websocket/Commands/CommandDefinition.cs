using System;

namespace PlayniteWebsocket.Core.Commands
{
    public class CommandDefinition
    {
        public string Name { get; set; }
        public Type RequestType { get; set; }
        public Type ResponseType { get; set; }
        public Type HandlerType { get; set; }
    }
}
