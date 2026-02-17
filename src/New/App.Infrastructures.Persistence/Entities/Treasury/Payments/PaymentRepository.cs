using App.Core.Domain.Treasury.Payments;
using App.Framework.DI;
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
}
