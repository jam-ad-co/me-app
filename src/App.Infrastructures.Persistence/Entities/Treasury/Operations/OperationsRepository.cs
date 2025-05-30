using App.Core.Domain.Treasury.Operations;
using App.Framework.DI;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Treasury.Operations
{
    [ServiceRegistration(serviceType: typeof(IOperationsRepository), lifetime: ServiceLifetime.Scoped)]
    internal class OperationsRepository : Repository<Operation, short>, IOperationsRepository
    {
        public OperationsRepository(ApplicationDbContext applicationDbContext) 
            : base(applicationDbContext)
        {
        }

        public override async Task<short> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return (short)  await ApplicationDbContext.GenerateNextSequenceAsync<Operation>(cancellationToken);
        }
    }
}
