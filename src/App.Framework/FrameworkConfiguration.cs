using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyModel;
using System.Reflection;

namespace App.Framework
{
    public class FrameworkConfiguration 
    {
        private IEnumerable<string> assemblyNamesForLoad;
        internal FrameworkConfiguration(IServiceCollection services)
        {
            Services = services;
        }

        internal IServiceCollection Services { get; private set; }
        public IList<Assembly> Assemblies { get; private set; } = new List<Assembly>();
        public IEnumerable<string> AssemblyNamesForLoad
        {
            get
            {
                return assemblyNamesForLoad;
            }
            set
            {
                assemblyNamesForLoad = value;
                loadAllAssemblies();
            }
        }


        private void loadAllAssemblies()
        {
            Assemblies = new List<Assembly>();
            foreach (var library in DependencyContext.Default.RuntimeLibraries)
            {
                if (assemblyNamesForLoad.Any(x => library.Name.Contains(x, StringComparison.OrdinalIgnoreCase)))
                {
                    var assembly = Assembly.Load(new AssemblyName(library.Name));
                    Assemblies.Add(assembly);
                }
            };
        }
    }
}
