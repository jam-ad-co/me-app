using App.Shared.Domain;

namespace App.Core.Domain.Common.CashDesks
{
    public interface ICashDesksRepository : ICodedEntityRepository<CashDesk, int> 
    {
        Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default);
    }
}
