using App.Core.Domain.Banks.Entities;

namespace App.Core.Domain.Banks.Contracts
{
    public interface IBanksRepository : IRepository<Bank, long>
    {
        Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default);
        Task<bool> TitleExistsAsync(long currentId, string newTitle, CancellationToken cancellationToken = default);
    }
}