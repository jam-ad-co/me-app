using App.Shared.Domain;

namespace App.Core.Domain.Common.Warehouses
{
    public interface IWarehousesRepository : ICodedEntityRepository<Warehouse, short>
    {
        Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default);
    }
}
