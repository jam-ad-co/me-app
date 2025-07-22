using App.Shared.Domain;

namespace App.Core.Domain.Common.Banks
{
    public interface IBanksRepository : IRepository<Bank, short>
    {
        Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default);
    }
}
