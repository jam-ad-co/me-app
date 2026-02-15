using App.Shared.Domain;

namespace App.Core.Domain.Treasury.Payments
{
    public interface IPaymentRepository : INumberedEntityRepository<Payment, long> 
    {
    }


}
