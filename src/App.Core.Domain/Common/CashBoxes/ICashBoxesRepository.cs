namespace App.Core.Domain.Common.CashBoxes
{
    public interface ICashBoxesRepository : IRepository<CashBox, short>
    {
        Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default);
        Task<bool> TitleExistsAsync(string code, CancellationToken cancellationToken = default);
    }
}
