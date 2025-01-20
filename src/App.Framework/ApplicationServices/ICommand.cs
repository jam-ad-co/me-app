using App.Framework.ApplicationServices.Pipeline;
using App.Framework.ApplicationServices.Pipes;
using App.Framework.DI;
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

    public interface IQuery<TResponse> : IRequest<TResponse>
    {
    }

    public interface IIQueryHandler<TCommand, TResponse> : IRequestHandler<TCommand, TResponse>
        where TCommand : IQuery<TResponse>
    {
    }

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

    public class ApplicationServicesOptions
    {
        private readonly List<Type> commandPipes = [];
        private readonly List<Type> queryPipes = [];

        public IEnumerable<Type> CommandPipes => commandPipes;
        public IEnumerable<Type> QueryPipes => queryPipes;

        public ApplicationServicesOptions AddCommandPipe<TPipe>()
            where TPipe : IPipe
        {
            commandPipes.Add(typeof(TPipe));
            return this;
        }

        public ApplicationServicesOptions AddQueryPipe<TPipe>()
            where TPipe : IPipe
        {
            queryPipes.Add(typeof(TPipe));
            return this;
        }
    }

    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, Action<ApplicationServicesOptions> configure = default) 
        {
            var applicationServicesOptions = new ApplicationServicesOptions();
            configure?.Invoke(applicationServicesOptions);

            #region command_pipeline

            if (!applicationServicesOptions.CommandPipes.Any(type => type == typeof(ResolverPipe)))
                applicationServicesOptions.AddCommandPipe<ResolverPipe>();

            foreach (var pipe in applicationServicesOptions.CommandPipes) 
            {
                if(!services.IsRegistered(pipe))
                    services.AddScoped(pipe);
            }

            services.AddSingleton(sp =>
            {
                var builder = new PipelineBuilder<CommandPipeline>();

                foreach (var pipe in applicationServicesOptions.CommandPipes)
                    builder.AddPipe(pipe);

                return builder;
            });

            services.AddScoped(sp =>
            {
                var builder = sp.GetRequiredService<PipelineBuilder<CommandPipeline>>();
                var pipeline = builder.Build(sp);
                return pipeline;
            });

            services.AddScoped<CommandPipeline>();

            #endregion

            #region query_pipeline

            if (!applicationServicesOptions.QueryPipes.Any(type => type == typeof(ResolverPipe)))
                applicationServicesOptions.AddQueryPipe<ResolverPipe>();

            foreach (var pipe in applicationServicesOptions.QueryPipes)
            {
                if (!services.IsRegistered(pipe))
                    services.AddScoped(pipe);
            }

            services.AddSingleton(sp =>
            {
                var builder = new PipelineBuilder<QueryPipeline>();

                foreach (var pipe in applicationServicesOptions.QueryPipes)
                    builder.AddPipe(pipe);

                return builder;
            });

            services.AddScoped(sp =>
            {
                var builder = sp.GetRequiredService<PipelineBuilder<QueryPipeline>>();
                var pipeline = builder.Build(sp);
                return pipeline;
            });

            services.AddScoped<QueryPipeline>();

            #endregion

            return services;
        }
    }
}
