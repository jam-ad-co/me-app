//using App.Core.Domain.Treasury.PredefinedAccountMappings;
//using App.Framework.DI;
//using Microsoft.Extensions.DependencyInjection;

//namespace App.Infrastructures.Persistence.Entities.Treasury.PredefinedAccountMappings
//{
//    [ServiceRegistration(serviceType: typeof(IPredefinedAccountMappingsRepository), lifetime: ServiceLifetime.Scoped)]
//    public class PredefinedAccountMappingsRepository : Repository<PredefinedAccountMapping, short>, IPredefinedAccountMappingsRepository
//    {
//        public PredefinedAccountMappingsRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
//        {
//        }

//        public override async Task<short> GenerateNextIdAsync(CancellationToken cancellationToken = default)
//        {
//            return (short)await ApplicationDbContext.GenerateNextSequenceAsync<PredefinedAccountMapping>(cancellationToken);
//        }
//    }
//}
