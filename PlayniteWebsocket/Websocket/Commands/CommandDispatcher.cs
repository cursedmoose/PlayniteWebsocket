using PlayniteWebsocket.Core;
using PlayniteWebsocket.Plugin.Websocket.Commands;
using System;
using System.Collections.Generic;
using Newtonsoft.Json;

public class CommandDispatcher
{
    private readonly Dictionary<string, IPlayniteCommandHandler> _handlers;
    private readonly JsonSerializerSettings _json;

    public CommandDispatcher(JsonSerializerSettings json)
    {
        _json = json;
        _handlers = new Dictionary<string, IPlayniteCommandHandler>();

        foreach (var command in CommandRegistry.Commands.Values)
        {
            var name = command.Name;
            var handlerType = command.HandlerType;

            if (_handlers.ContainsKey(name))
                continue;

            var handler = (IPlayniteCommandHandler)Activator.CreateInstance(handlerType);

            _handlers[name] = handler;
        }
    }

    public PlayniteWebsocketMessage Dispatch(PlayniteWebsocketMessage message, RequestContext context)
    {

        if (!CommandRegistry.Commands.TryGetValue(message.Name, out var command))
            throw new InvalidOperationException($"Unknown command: {message.Name}");

        var request = message.Data;

        if (!_handlers.TryGetValue(command.Name, out var handler))
            throw new InvalidOperationException($"Handler not found: {command.HandlerType}");

        var response = handler.Handle(request, context);

        return new PlayniteWebsocketMessage
        {
            Type = PlayniteWebsocketMessageType.Response,
            Name = message.Name,
            RequestId = message.RequestId,
            Data = JsonConvert.SerializeObject(response)
        };
    }
}