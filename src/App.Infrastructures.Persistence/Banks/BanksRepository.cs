using App.Core.Domain.Banks.Contracts;
using App.Core.Domain.Banks.Entities;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Banks
{
    [ServiceRegistration(serviceType: typeof(IBanksRepository), lifetime: ServiceLifetime.Scoped)]
    public class BanksRepository : IBanksRepository
    {
        private readonly ApplicationDbContext applicationDbContext;

        public BanksRepository(ApplicationDbContext applicationDbContext)
        {
            this.applicationDbContext = applicationDbContext;
        }

        public async Task<long> GenerateNextIdAsync()
        {
            return await applicationDbContext.GenerateNextIdAsync();
        }

        public async Task<Bank> FindAsync(long id)
        {
            return await applicationDbContext.Banks
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Bank> FindAsync(string title)
        {
            return await applicationDbContext.Banks
                .FirstOrDefaultAsync(x => x.Title == title);
        }

        public async Task AddAsync(Bank bank)
        {
            await applicationDbContext.Banks.AddAsync(bank);
        }

        public Task DeleteAsync(Bank bank)
        {
            applicationDbContext.Banks.Remove(bank);
            return Task.CompletedTask;
        }
    }
}
