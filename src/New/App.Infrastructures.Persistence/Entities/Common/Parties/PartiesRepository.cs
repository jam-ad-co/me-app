using App.Core.Domain.Common.Parties;
using Microsoft.EntityFrameworkCore;
using App.Framework.DI;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.Parties
{
    [ServiceRegistration(serviceType: typeof(IPartiesRepository), lifetime: ServiceLifetime.Scoped)]
    public class PartiesRepository : CodedEntityRepository<Party, int>, IPartiesRepository
    {
        public PartiesRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }
    }
}