using App.Core.Domain.Common.TransactionHistories;
using App.Framework.DI;
using App.Infrastructures.Persistence.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace App.Infrastructures.Persistence.Entities.Common.TransactionHistories
{
    [ServiceRegistration(serviceType: typeof(ITransactionHistoriesRepository), lifetime: ServiceLifetime.Scoped)]
    public class TransactionHistoriesRepository : Repository<TransactionHistory, long>, ITransactionHistoriesRepository
    {
        public TransactionHistoriesRepository(ApplicationDbContext applicationDbContext) 
            : base(applicationDbContext)
        {
        }

        public override async Task<long> GenerateNextIdAsync(CancellationToken cancellationToken = default)
        {
            return await ApplicationDbContext.GenerateNextSequenceAsync<TransactionHistory>(cancellationToken);
        }

        public async Task RemoveByDocumentAsync(DocumentType documentType, long documentId)
        {
            await ApplicationDbContext.TransactionHistories
                .RemoveRangeWhereAsync(x => x.DocumentType == documentType
                    && x.DocumentId == documentId);
        }
    }
}
