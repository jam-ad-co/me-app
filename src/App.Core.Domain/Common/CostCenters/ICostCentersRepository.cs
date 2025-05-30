namespace App.Core.Domain.Common.CostCenters
{
    public interface ICostCentersRepository : IRepository<CostCenter, int>
    {
        Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default);
        Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default);
    }
}
