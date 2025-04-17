using Microsoft.EntityFrameworkCore;
using App.Core.Domain.Common.Groups;
using App.Framework.DI;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.Groups
{
    [ServiceRegistration(serviceType: typeof(IGroupsRepository), lifetime: ServiceLifetime.Scoped)]
    public class GroupsRepository : Repository<Group, short>, IGroupsRepository
    {
        public GroupsRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public override async Task<short> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return (short)await ApplicationDbContext.GenerateNextSequenceAsync<Group>(cancellationToken);
        }

        public async Task<bool> TitleExistsAsync(GroupType type, string title, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.Groups
                .AnyAsync(x => x.Type == type && x.Title == title, cancellationToken);
        }
    }
}
