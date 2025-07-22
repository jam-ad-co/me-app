using App.Shared.Domain;

namespace App.Core.Domain.Common.Units
{
    public interface IUnitsRepository : IRepository<Unit, short>
    {
        Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default);
    }
}
