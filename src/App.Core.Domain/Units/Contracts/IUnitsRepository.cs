using App.Core.Domain.Units.Entities;

namespace App.Core.Domain.Units.Contracts
{
    public interface IUnitsRepository : IRepository<Unit, long>
    {
        Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default);
        Task<bool> TitleExistsAsync(long currentId, string newTitle, CancellationToken cancellationToken = default);
    }
}
