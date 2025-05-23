//using App.Core.Domain.Treasury.ContextualAccountMappings;
//using App.Framework.DI;
//using Microsoft.Extensions.DependencyInjection;

//namespace App.Infrastructures.Persistence.Entities.Treasury.ContextualAccountMappings
//{
//    [ServiceRegistration(serviceType: typeof(IContextualAccountMappingsRepository), lifetime: ServiceLifetime.Scoped)]
//    public class ContextualAccountMappingsRepository : Repository<ContextualAccountMapping, short>, IContextualAccountMappingsRepository
//    {
//        public ContextualAccountMappingsRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
//        {
//        }

//        public override async Task<short> GenerateNextIdAsync(CancellationToken cancellationToken = default)
//        {
//            return (short) await ApplicationDbContext.GenerateNextSequenceAsync<ContextualAccountMapping>(cancellationToken);
//        }
//    }
//}
