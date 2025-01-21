namespace App.Framework.ApplicationServices.Pipeline
{
    public interface IPipeline<T>
    {
        public Task<TResponse> SendAsync<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);
    }

    public class Pipeline<T> : IPipeline<T>
    {
        private readonly IPipe pipe;

        public Pipeline(IPipe pipe)
        {
            this.pipe = pipe;
        }

        public async Task<TResponse> SendAsync<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            return await pipe.InvokeAsync(request, cancellationToken);
        }
    }
}
