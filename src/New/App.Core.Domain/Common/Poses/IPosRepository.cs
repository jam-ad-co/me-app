using App.Shared.Domain;

namespace App.Core.Domain.Common.Poses
{
    public interface IPosRepository : ICodedEntityRepository<Pos, int>
    {
        Task<bool> TerminalNumberExistsAsync(string teminalNumber, CancellationToken cancellationToken = default);
    }
}
