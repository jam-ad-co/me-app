namespace App.Framework.ApplicationServices.Pipeline
{
    public interface IPipe
    {
        IPipe Next { get; set; }
        Task<TResponse> InvokeAsync<TResponse>(IRequest<TResponse> request, PipelineContext Context, CancellationToken cancellationToken = default);
    }

    public abstract class Pipe : IPipe
    {
        public IPipe Next { get; set; }
        public abstract Task<TResponse> InvokeAsync<TResponse>(IRequest<TResponse> request, PipelineContext Context, CancellationToken cancellationToken = default);
    }
}
