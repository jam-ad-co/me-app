using Microsoft.Extensions.DependencyInjection;

namespace App.Framework.ApplicationServices.Pipeline
{
    public class PipelineBuilder<T>
    {
        private List<Type> pipes = [];

        public PipelineBuilder<T> AddPipe(Type type)
        {
            if (!type.IsAssignableTo(typeof(IPipe)))
                throw new ArgumentOutOfRangeException(nameof(type), $"type should be assignable {nameof(IPipe)}");

            pipes.Add(type);
            return this;
        }

        public PipelineBuilder<T> AddPipe(params Type[] types)
        {
            foreach (var type in types)
                AddPipe(type);

            return this;
        }

        public PipelineBuilder<T> AddPipe<TPipe>()
            where TPipe : IPipe
        {
            return AddPipe(typeof(TPipe));
        }

        public Pipeline<T> Build(IServiceProvider serviceProvider)
        {
            IPipe firstPipe = new ShortCircuitPipe();
            var context = CreatePipelineContext(serviceProvider);

            for (int i = pipes.Count -1 ; i >= 0; i--)
            {
                var pipe = (IPipe)serviceProvider.GetRequiredService(pipes[i]);
                pipe.Next = firstPipe;
                pipe.Context = context;
                firstPipe = pipe;
            }

            var pipeline = new Pipeline<T>(firstPipe);
            return pipeline;
        }

        private PipelineContext CreatePipelineContext(IServiceProvider serviceProvider) 
        {
            var factory = serviceProvider.GetService<IPipelineContextFactory>();
            if (factory == null)
                return new PipelineContext()
                {
                    ServiceProvider = serviceProvider
                };

            return factory.Create(serviceProvider);
        }
    }
}
