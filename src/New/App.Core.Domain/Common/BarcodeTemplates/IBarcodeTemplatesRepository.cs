using App.Shared.Domain;

namespace App.Core.Domain.Common.BarcodeTemplates
{
    public interface IBarcodeTemplatesRepository : IRepository<BarcodeTemplate, int> 
    {
        Task<bool> MaskExistsAsync(string mask, CancellationToken cancellationToken = default);
    }
}
