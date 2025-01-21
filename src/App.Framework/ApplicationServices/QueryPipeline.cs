using App.Framework.ApplicationServices.Pipeline;

namespace App.Framework.ApplicationServices
{
    public class QueryPipeline
    {
        private readonly Pipeline<QueryPipeline> pipeline;

        public QueryPipeline(Pipeline<QueryPipeline> pipeline)
        {
            this.pipeline = pipeline;
        }
        public async Task<TResponse> SendAsync<TResponse>(IQuery<TResponse> command, CancellationToken cancellationToken = default)
        {
            return await pipeline.SendAsync(command, cancellationToken);
        }
    }
}
