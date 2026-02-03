using App.Shared.Domain;

namespace App.Core.Domain.Common.CostCenters
{
    public interface ICostCentersRepository : ICodedEntityRepository<CostCenter, int> 
    {
        Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default);
    }
}
