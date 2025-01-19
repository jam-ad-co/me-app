using Microsoft.Extensions.DependencyInjection;

namespace App.Framework.ApplicationServices.Pipeline
{
    public interface IRequest<TResponse>
    {
    }

    public interface IRequestHandler<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        Task<TResponse> HandleAsync(TRequest request, CancellationToken cancellationToken);
    }

    public interface IPipe
    {
        IPipe Next { get; set; }
        Task<TResponse> InvokeAsync<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken);
    }

    public abstract class Pipe : IPipe
    {
        public IPipe Next { get; set; }
        public abstract Task<TResponse> InvokeAsync<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken);
    }

    public interface IPipeline<T>
    {
        public Task<TResponse> SendAsync<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken);
    }

    public class PipelineBuilder<T> 
    {
        private List<Type> pipes;
        private readonly IServiceProvider serviceProvider;

        public PipelineBuilder(IServiceProvider serviceProvider)
        {
            this.serviceProvider = serviceProvider;
        }

        public PipelineBuilder<T> AddPipe(Type type) 
        {
            if (type.IsAssignableTo(typeof(IPipe)))
                throw new ArgumentOutOfRangeException(nameof(type), $"type should be assignable {nameof(IPipe)}");

            pipes.Add(type);
            return this;
        }

        public PipelineBuilder<T> AddPipe(params Type[] types)
        {
            foreach (var type in types)
                AddPipe(type);

            return this;
        }

        public PipelineBuilder<T> AddPipe<TPipe>()
            where TPipe : IPipe
        {
            return AddPipe(typeof(TPipe));
        }

        public Pipeline<T> Build() 
        {
            IPipe firstPipe = new ShortCircuitPipe();
            foreach (var pipeType in pipes)
            {
                var pipe = (IPipe)serviceProvider.GetRequiredService(pipeType);
                pipe.Next = firstPipe;
                firstPipe = pipe;
            }

            var pipeline = new Pipeline<T>(firstPipe);
            return pipeline;
        }
    }

    public class Pipeline<T> : IPipeline<T>
    {
        private readonly IPipe pipe;

        public Pipeline(IPipe pipe)
        {
            this.pipe = pipe;
        }
        public async Task<TResponse> SendAsync<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken)
        {
            return await pipe.InvokeAsync(request, cancellationToken);
        }
    }

    public class ShortCircuitPipe : IPipe
    {
        public IPipe Next { get; set; } = null;
        public Task<TResponse> InvokeAsync<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken)
        {
            throw new EndOfPipelineException();
        }
    }

    public class EndOfPipelineException : Exception
    {
        public EndOfPipelineException() : base("Next pipe dose not exists.")
        {
        }
    }
}
