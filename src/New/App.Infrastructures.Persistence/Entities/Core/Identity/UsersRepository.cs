using App.Core.Domain.Core.Identity;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Core.Identity
{
    [ServiceRegistration(serviceType: typeof(IUsersRepository), lifetime: ServiceLifetime.Scoped)]
    public class UsersRepository : IUsersRepository
    {
        private readonly ApplicationDbContext applicationDbContext;

        public UsersRepository(ApplicationDbContext applicationDbContext)
        {
            this.applicationDbContext = applicationDbContext;
        }

        public async Task<User> GetAsync(int id, CancellationToken cancellationToken = default)
        {
            return await applicationDbContext.Users.FirstOrDefaultAsync(x => x.Id == id);
        }
    }

}
