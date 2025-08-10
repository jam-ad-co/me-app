using App.Shared.Domain;

namespace App.Core.Domain.Common.Warehouses
{
    public interface IWarehousesRepository : IRepository<Warehouse, short>
    {
        Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default);
        Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default);
    }
}
