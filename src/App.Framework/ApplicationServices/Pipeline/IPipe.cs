namespace App.Framework.ApplicationServices.Pipeline
{
    public interface IPipe
    {
        IPipe Next { get; set; }
        PipelineContext Context { get; set; }
        Task<TResponse> InvokeAsync<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);
    }

    public abstract class Pipe : IPipe
    {
        public IPipe Next { get; set; }
        public PipelineContext Context { get; set; }
        public abstract Task<TResponse> InvokeAsync<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default);
    }
}
