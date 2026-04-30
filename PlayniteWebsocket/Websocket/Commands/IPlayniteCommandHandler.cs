using System;

namespace PlayniteWebsocket.Plugin.Websocket.Commands
{
    public interface IPlayniteCommandHandler<TRequest, TResponse>
    {
        TResponse Handle(TRequest request, RequestContext context);
    }

    public interface IPlayniteCommandHandler
    {
        Type RequestType { get; }
        Type ResponseType { get; }

        object Handle(object request, RequestContext context);
    }

    public abstract class PlayniteCommandHandler<TRequest, TResponse>
    : IPlayniteCommandHandler<TRequest, TResponse>, IPlayniteCommandHandler
    {
        public Type RequestType => typeof(TRequest);
        public Type ResponseType => typeof(TResponse);

        public abstract TResponse Handle(TRequest request, RequestContext context);

        object IPlayniteCommandHandler.Handle(object request, RequestContext context)
        {
            return Handle((TRequest)request, context);
        }
    }
}
