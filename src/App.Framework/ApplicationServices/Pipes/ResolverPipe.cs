using App.Framework.ApplicationServices.Pipeline;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace App.Framework.ApplicationServices.Pipes
{
    public class ResolverPipe : Pipe
    {
        private readonly ILogger<ResolverPipe> logger;
        private readonly IServiceProvider serviceProvider;
        private static readonly ConcurrentDictionary<Type, Func<IServiceProvider, object, CancellationToken, Task<object>>> handlerCashe = new();

        public ResolverPipe(ILogger<ResolverPipe> logger,
            IServiceProvider serviceProvider)
        {
            this.logger = logger;
            this.serviceProvider = serviceProvider;
        }

        public override async Task<TResponse> InvokeAsync<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            var handlerDelegate = handlerCashe.GetOrAdd(request.GetType(), createHandlerDelegate(request));
            var result = await handlerDelegate(serviceProvider, request, cancellationToken);
            return (TResponse)result;
        }

        private Func<IServiceProvider, object, CancellationToken, Task<object>> createHandlerDelegate<TResponse>(IRequest<TResponse> request)
        {
            var handlerType = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));
            var handleMethod = handlerType.GetMethod("HandleAsync");
            var contextPropery = handlerType.GetProperty("Context");

            return async (serviceProvider, request, cancellationToken) =>
            {
                var handler = serviceProvider.GetRequiredService(handlerType);

                if (handler == null)
                    throw new InvalidOperationException($"Handler for type '{handlerType.FullName}' not registered.");

                contextPropery.SetValue(handler, Context);

                var result = (Task<TResponse>)handleMethod.Invoke(handler, [request, cancellationToken]);
                return await result;
            };
        }

        #region other_ways_to_find_and_call_handler

        private async Task<TResponse> runUsingReflection<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken)
        {
            var handlerType = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));
            var handler = serviceProvider.GetRequiredService(handlerType);

            if (handler == null)
                throw new InvalidOperationException($"Handler for type '{handlerType.FullName}' not registered.");

            var handleMethod = handlerType.GetMethod("HandleAsync");
            var result = (Task<TResponse>)handleMethod.Invoke(handler, [request, cancellationToken]);
            return await result;
        }

        private async Task<TResponse> runUsingDynamci<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken)
        {
            var handlerType = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));
            var handler = serviceProvider.GetService(handlerType);

            if (handler == null)
                throw new InvalidOperationException($"Handler for type '{handlerType.FullName}' not registered.");

            ((dynamic)handler).Context = Context;

            var typedHandler = (dynamic)handler;

            return await typedHandler.HandleAsync((dynamic)request, cancellationToken);
        }

        #endregion
    }
}