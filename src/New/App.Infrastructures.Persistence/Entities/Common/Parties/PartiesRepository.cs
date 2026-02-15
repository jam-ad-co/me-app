using App.Core.Domain.Common.Parties;
using Microsoft.EntityFrameworkCore;
using App.Framework.DI;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.Parties
{
    [ServiceRegistration(serviceType: typeof(IPartyRepository), lifetime: ServiceLifetime.Scoped)]
    public class PartiesRepository : CodedEntityRepository<Party, int>, IPartyRepository
    {
        public PartiesRepository(WriteDbContext applicationDbContext) : base(applicationDbContext)
        {
        }
    }
}