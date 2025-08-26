using App.Shared.Domain;

namespace App.Core.Domain.Common.Parties
{
    public interface IPartiesRepository : ICodedEntityRepository<Party, int>
    {
    }
}
