using App.Shared.Domain;

namespace App.Core.Domain.Common.BarcodeTemplates
{
    public interface IBarcodeTemplateRepository : IRepository<BarcodeTemplate, int> 
    {
        Task<bool> MaskExistsAsync(string mask, CancellationToken cancellationToken = default);
    }
}
