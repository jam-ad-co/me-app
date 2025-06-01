using App.Core.Domain.Treasury.Payments;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Treasury.Payments
{
    [ServiceRegistration(typeof(IPaymentsRepository), ServiceLifetime.Scoped)]
    public class PaymentsRepository : Repository<Payment, long>, IPaymentsRepository
    {
        public PaymentsRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public override async Task<Payment> GetAsync(long id, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.Payments
                .Include(x => x.Cashes)
                .Include(x => x.BankTransfers)
                .Include(x => x.Cheques)
                .Include(x => x.ChequeEndorsements)
                .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public override async Task<long> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.GenerateNextSequenceAsync<Payment>(cancellationToken);
        }
    }
}
