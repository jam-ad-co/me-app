using App.Framework.ApplicationServices.Pipeline;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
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
            //var handlerType = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));
            //var handler = serviceProvider.GetRequiredService(handlerType);
            //var handleMethod = handlerType.GetMethod("HandleAsync");
            //var result = (Task<TResponse>)handleMethod.Invoke(handler, [request, cancellationToken]);
            //return await result;

            //var handlerDelegate = handlerCashe.GetOrAdd(request.GetType(), createHandlerDelegate(request));
            //var result = await handlerDelegate(serviceProvider, request, cancellationToken);
            //return (TResponse)result;

            var handlerType = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));
            var handler = serviceProvider.GetService(handlerType);

            if (handler == null)
                throw new InvalidOperationException($"Handler for type '{handlerType.FullName}' not registered.");

            // Cast to ICommandHandler<TRequest, TResponse>
            var typedHandler = (dynamic)handler;

            // Call the HandleAsync method dynamically
            return await typedHandler.HandleAsync((dynamic)request, cancellationToken);
        }

        //private Func<IServiceProvider, object, CancellationToken, Task<object>> createHandlerDelegate<TResponse>(IRequest<TResponse> request) 
        //{
        //    var handlerType = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));
        //    var handleMethod = handlerType.GetMethod("HandleAsync");
        //    return async (serviceProvider, request, cancellationToken) =>
        //    {
        //        var handler = serviceProvider.GetRequiredService(handlerType);
        //        var result = (Task<TResponse>)handleMethod.Invoke(handler, [request, cancellationToken]);
        //        return await result;
        //    };
        //}
    }
}