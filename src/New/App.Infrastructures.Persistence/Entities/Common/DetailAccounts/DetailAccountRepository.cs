using App.Core.Domain.Common.DetailAccounts;
using App.Framework.DI;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.DetailAccounts
{
    [ServiceRegistration(serviceType: typeof(IDetailAccountRepository), lifetime: ServiceLifetime.Scoped)]
    public class DetailAccountRepository : CodedEntityRepository<DetailAccount, int>, IDetailAccountRepository
    {
        public DetailAccountRepository(WriteDbContext applicationDbContext) : base(applicationDbContext)
        {
        }
    }
}
