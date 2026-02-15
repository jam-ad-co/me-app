using App.Core.Domain.Treasury.Payments;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Treasury.Payments
{
    [ServiceRegistration(serviceType: typeof(IPaymentRepository), lifetime: ServiceLifetime.Scoped)]
    public class PaymentRepository : NumberedEntityRepository<Payment, long>, IPaymentRepository
    {
        public PaymentRepository(WriteDbContext applicationDbContext) : base(applicationDbContext)
        {
        }
    }

    internal class PaymentTypeConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.Ignore(x => x.Type);
        }
    }
}
