using App.Shared.Domain;

namespace App.Core.Domain.Common.CashDesks
{
    public interface ICashDesksRepository : IRepository<CashDesk, int> 
    {
        Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default);
        Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default);
    }
}
