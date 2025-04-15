namespace App.Framework.ApplicationServices.Pipeline
{
    public interface IPipeline<T>
    {
        public Task<TResponse> SendAsync<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);
    }

    public class Pipeline<T> : IPipeline<T>
    {
        private readonly IPipe pipe;
        private readonly PipelineContext pipelineContext;

        public Pipeline(IPipe pipe, PipelineContext pipelineContext)
        {
            this.pipe = pipe;
            this.pipelineContext = pipelineContext;
        }

        public async Task<TResponse> SendAsync<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            return await pipe.InvokeAsync(request, pipelineContext, cancellationToken);
        }
    }
}
