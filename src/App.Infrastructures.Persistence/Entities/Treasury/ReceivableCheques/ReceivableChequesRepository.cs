using App.Core.Domain.Treasury.ReceivableCheques;
using App.Framework.DI;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Treasury.ReceivableCheques
{
    [ServiceRegistration(typeof(IReceivableChequesRepository), ServiceLifetime.Scoped)]
    public class ReceivableChequesRepository : Repository<ReceivableCheque, long>, IReceivableChequesRepository
    {
        public ReceivableChequesRepository(ApplicationDbContext applicationDbContext) 
            : base(applicationDbContext)
        {
        }

        public override async Task<long> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.GenerateNextSequenceAsync<ReceivableCheque>(cancellationToken);
        }
    }
}
