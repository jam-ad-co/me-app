using App.Framework.ApplicationServices.Pipeline;
using App.Framework.ApplicationServices.Pipes;
using App.Framework.DI;
using Microsoft.Extensions.DependencyInjection;
using Scrutor;

namespace App.Framework.ApplicationServices
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(this FrameworkConfiguration frameworkConfiguration, Action<ApplicationServiceConfiguration> configure = default)
        {
            var services = frameworkConfiguration.Services;

            var applicationServicesConfiguration = new ApplicationServiceConfiguration();
            configure?.Invoke(applicationServicesConfiguration);

            #region register_command_pipeline

            if (!applicationServicesConfiguration.CommandPipes.Any(type => type == typeof(ResolverPipe)))
                applicationServicesConfiguration.AddCommandPipe<ResolverPipe>();

            foreach (var pipe in applicationServicesConfiguration.CommandPipes)
            {
                if (!services.IsRegistered(pipe))
                    services.AddScoped(pipe);
            }

            services.AddSingleton(sp =>
            {
                var builder = new PipelineBuilder<CommandPipeline>();

                foreach (var pipe in applicationServicesConfiguration.CommandPipes)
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

            #region register_query_pipeline

            if (!applicationServicesConfiguration.QueryPipes.Any(type => type == typeof(ResolverPipe)))
                applicationServicesConfiguration.AddQueryPipe<ResolverPipe>();

            foreach (var pipe in applicationServicesConfiguration.QueryPipes)
            {
                if (!services.IsRegistered(pipe))
                    services.AddScoped(pipe);
            }

            services.AddSingleton(sp =>
            {
                var builder = new PipelineBuilder<QueryPipeline>();

                foreach (var pipe in applicationServicesConfiguration.QueryPipes)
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

            #region register_handlers

            services.Scan(source => source.FromAssemblies(frameworkConfiguration.Assemblies)
                .AddClasses(classes => classes.AssignableTo(typeof(IRequestHandler<,>)))
                .UsingRegistrationStrategy(RegistrationStrategy.Append)
                .AsImplementedInterfaces()
                .WithScopedLifetime());

            #endregion

            return services;
        }
    }
}
