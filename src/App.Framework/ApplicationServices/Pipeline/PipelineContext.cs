namespace App.Framework.ApplicationServices.Pipeline
{
    public class PipelineContext 
    {
        public IDictionary<object, object> Items { get; set; } = new Dictionary<object, object>();
        public IServiceProvider ServiceProvider { get; set; }
    }

    public interface IPipelineContextFactory 
    {
        PipelineContext Create(IServiceProvider serviceProvider);
    }

    public class DefaultPipelineContextFactory : IPipelineContextFactory
    {
        public virtual PipelineContext Create(IServiceProvider serviceProvider)
        {
            return new PipelineContext()
            {
                ServiceProvider = serviceProvider,
            };
        }
    }
}
