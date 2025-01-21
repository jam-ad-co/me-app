using App.Framework.ApplicationServices.Pipeline;

namespace App.Framework.ApplicationServices
{
    public class ApplicationServiceConfiguration
    {
        private readonly List<Type> commandPipes = [];
        private readonly List<Type> queryPipes = [];

        public IEnumerable<Type> CommandPipes => commandPipes;
        public IEnumerable<Type> QueryPipes => queryPipes;

        public ApplicationServiceConfiguration AddCommandPipe<TPipe>()
            where TPipe : IPipe
        {
            commandPipes.Add(typeof(TPipe));
            return this;
        }

        public ApplicationServiceConfiguration AddQueryPipe<TPipe>()
            where TPipe : IPipe
        {
            queryPipes.Add(typeof(TPipe));
            return this;
        }
    }
}
