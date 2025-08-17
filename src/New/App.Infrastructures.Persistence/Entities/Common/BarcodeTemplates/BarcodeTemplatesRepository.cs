using App.Core.Domain.Common.BarcodeTemplates;
using App.Framework.DI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.BarcodeTemplates
{
    [ServiceRegistration(serviceType: typeof(IBarcodeTemplatesRepository), lifetime: ServiceLifetime.Scoped)]
    public class BarcodeTemplatesRepository : Repository<BarcodeTemplate, int>, IBarcodeTemplatesRepository
    {
        public BarcodeTemplatesRepository(ApplicationDbContext applicationDbContext) : base(applicationDbContext)
        {
        }

        public async Task<bool> MaskExistsAsync(string mask, CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.BarcodeTemplates
                .AnyAsync(x => x.Mask == mask);  
        }
    }
}
