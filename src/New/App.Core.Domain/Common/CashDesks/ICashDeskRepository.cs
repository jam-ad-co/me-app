using App.Shared.Domain;

namespace App.Core.Domain.Common.CashDesks
{
    public interface ICashDeskRepository : ICodedEntityRepository<CashDesk, int> 
    {
        Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default);
    }
}
