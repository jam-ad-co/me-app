using App.Framework.ApplicationServices.Pipeline;

namespace App.Framework.ApplicationServices
{
    public interface IQueryHandler<TCommand, TResponse> : IRequestHandler<TCommand, TResponse>
        where TCommand : IQuery<TResponse>
    {
    }

    public abstract class QueryHandler<TQuery, TResponse> : IQueryHandler<TQuery, TResponse>
        where TQuery : IQuery<TResponse>
    {
        public PipelineContext Context { get; set; }
        public abstract Task<TResponse> HandleAsync(TQuery query, CancellationToken cancellationToken = default);
    }
}
