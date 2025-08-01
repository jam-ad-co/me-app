using App.Shared.Domain;

namespace App.Core.Domain.Common.Parties
{
    public interface IPartiesRepository : IRepository<Party, int>
    {
        Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default);
    }
}
