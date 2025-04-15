namespace App.Framework.ApplicationServices.Pipeline
{
    public interface IRequestHandler<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        PipelineContext Context { get; set; }
        Task<TResponse> HandleAsync(TRequest request, CancellationToken cancellationToken = default);
    }
}
