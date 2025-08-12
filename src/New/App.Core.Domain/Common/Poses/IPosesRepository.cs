using App.Shared.Domain;

namespace App.Core.Domain.Common.Poses
{
    public interface IPosesRepository : IRepository<Pos, int>
    {
        Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default);
        Task<bool> TerminalNumberExistsAsync(string teminalNumber, CancellationToken cancellationToken = default);
    }
}
