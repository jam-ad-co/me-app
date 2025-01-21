using App.Framework.ApplicationServices.Pipeline;

namespace App.Framework.ApplicationServices
{
    public class CommandPipeline
    {
        private readonly Pipeline<CommandPipeline> pipeline;

        public CommandPipeline(Pipeline<CommandPipeline> pipeline)
        {
            this.pipeline = pipeline;
        }
        public async Task<TResponse> SendAsync<TResponse>(ICommand<TResponse> command, CancellationToken cancellationToken = default)
        {
            return await pipeline.SendAsync(command, cancellationToken);
        }
    }
}
