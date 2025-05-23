//using App.Core.Domain.Treasury.Receipts;
//using App.Framework.DI;
//using Microsoft.Extensions.DependencyInjection;

//namespace App.Infrastructures.Persistence.Entities.Treasury.Receipts
//{
//    [ServiceRegistration(serviceType: typeof(IReceiptsRepository), lifetime: ServiceLifetime.Scoped)]
//    public class ReceiptsRepository : Repository<Receipt, long>, IReceiptsRepository
//    {
//        public ReceiptsRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
//        {
//        }

//        public override async Task<long> GenerateNextIdAsync(CancellationToken cancellationToken = default)
//        {
//            return await ApplicationDbContext.GenerateNextSequenceAsync<Receipt>(cancellationToken);
//        }
//    }
//}
