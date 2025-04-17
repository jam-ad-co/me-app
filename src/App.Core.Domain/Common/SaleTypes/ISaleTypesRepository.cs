using App.Core.Domain.Common.SaleTypes.Entities;

namespace App.Core.Domain.Common.SaleTypes
{
    public interface ISaleTypesRepository : IRepository<SaleType, short>
    {
        Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default);
    }
}
