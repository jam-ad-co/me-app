namespace App.Core.Domain.Common.Banks
{
    public interface IBanksRepository : IRepository<Bank, short>
    {
        Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default);
        Task<bool> TitleExistsAsync(string code, CancellationToken cancellationToken = default);
    }
}
