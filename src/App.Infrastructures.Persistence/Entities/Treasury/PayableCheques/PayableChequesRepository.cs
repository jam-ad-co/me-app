using App.Core.Domain.Treasury.PayableCheques;
using App.Framework.DI;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Treasury.PayableCheques
{
    [ServiceRegistration(typeof(IPayableChequesRepository), ServiceLifetime.Scoped)]
    public class PayableChequesRepository : Repository<PayableCheque, long>, IPayableChequesRepository
    {
        public PayableChequesRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public override async Task<long> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.GenerateNextSequenceAsync<PayableCheque>();
        }
    }
}
