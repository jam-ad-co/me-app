using App.Core.Domain.Banks.Entities;

namespace App.Core.Domain.Banks.Contracts
{
    public interface IBanksRepository
    {
        Task<long> GenerateNextIdAsync();
        Task<Bank> FindAsync(long id);
        Task<Bank> FindAsync(string title);
        Task AddAsync(Bank bank);
        Task DeleteAsync(Bank bank);
    }
}
