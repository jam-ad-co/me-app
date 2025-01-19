using App.Framework.ApplicationServices.Pipeline;
using Microsoft.Extensions.DependencyInjection;

namespace App.Framework.ApplicationServices
{
    public class VoidType
    {
        public static Task<VoidType> Task => System.Threading.Tasks.Task.FromResult(new VoidType());
    }

    public interface ICommand<TResponse> : IRequest<TResponse>
    {
    }

    public interface ICommand : IRequest<VoidType>
    {
    }
    public interface ICommandHandler<TCommand, TResponse> : IRequestHandler<TCommand, TResponse>
        where TCommand : ICommand<TResponse>
    {
    }

    public interface ICommandHandler<TCommand> : IRequestHandler<TCommand, VoidType>
        where TCommand : ICommand
    {
    }

    public class CommandPipeline
    {
        private readonly PipelineBuilder<CommandPipeline> pipelineBuilder;

        public CommandPipeline(PipelineBuilder<CommandPipeline> pipelineBuilder)
        {
            this.pipelineBuilder = pipelineBuilder;
        }
        public async Task<TResponse> SendAsync<TResponse>(ICommand<TResponse> command, CancellationToken cancellationToken)
        {
            var pipeline = pipelineBuilder.Build();
            return await pipeline.SendAsync(command, cancellationToken);
        }
    }

    public interface IQuery<TResponse> : IRequest<TResponse>
    {
    }

    public interface IIQueryHandler<TCommand, TResponse> : IRequestHandler<TCommand, TResponse>
        where TCommand : IQuery<TResponse>
    {
    }

    public class QueryPipeline
    {
        private readonly PipelineBuilder<QueryPipeline> pipelineBuilder;

        public QueryPipeline(PipelineBuilder<QueryPipeline> pipelineBuilder)
        {
            this.pipelineBuilder = pipelineBuilder;
        }
        public async Task<TResponse> SendAsync<TResponse>(IQuery<TResponse> command, CancellationToken cancellationToken)
        {
            var pipeline = pipelineBuilder.Build();
            return await pipeline.SendAsync(command, cancellationToken);
        }
    }

    public class ApplicationServicesOptions
    {
        private readonly PipelineBuilder<CommandPipeline> commandPipelineBuilder;
        private readonly PipelineBuilder<QueryPipeline> queryPipelineBuilder;

        public ApplicationServicesOptions(IServiceProvider serviceProvider)
        {
            commandPipelineBuilder = new(serviceProvider);
            queryPipelineBuilder = new(serviceProvider);
        }

        public ApplicationServicesOptions AddCommandPipe<TPipe>()
            where TPipe : IPipe
        {
            commandPipelineBuilder.AddPipe<TPipe>();
            return this;
        }

        public ApplicationServicesOptions AddQueryPipe<TPipe>()
            where TPipe : IPipe
        {
            queryPipelineBuilder.AddPipe<TPipe>();
            return this;
        }


    }

    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, Action<ApplicationServicesOptions> configure) 
        {
            services.AddScoped<PipelineBuilder<QueryPipeline>>(sp =>
            {
                return null;
            });
        }
    }
}
