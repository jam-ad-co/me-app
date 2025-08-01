using App.Shared.Domain;

namespace App.Core.Domain.Common.Groups
{
    public interface IGroupsRepository : IRepository<Group, short>
    {
        Task<bool> TitleExistsAsync(GroupType type, string title, CancellationToken cancellationToken = default);
    }
}
