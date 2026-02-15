using App.Core.Domain.Treasury.PayableCheckTransactions;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Treasury.PayableCheckTransactions
{
    [ServiceRegistration(serviceType: typeof(IPayableCheckTransactionRepository), lifetime: ServiceLifetime.Scoped)]
    public class PayableCheckTransactionRepository : NumberedEntityRepository<PayableCheckTransaction, long>, IPayableCheckTransactionRepository
    {
        public PayableCheckTransactionRepository(WriteDbContext applicationDbContext) : base(applicationDbContext)
        {
        }
    }

    public class PayableCheckTransactionTypeConfiguration : IEntityTypeConfiguration<PayableCheckTransaction>
    {
        public void Configure(EntityTypeBuilder<PayableCheckTransaction> builder)
        {
            
        }
    }
}
