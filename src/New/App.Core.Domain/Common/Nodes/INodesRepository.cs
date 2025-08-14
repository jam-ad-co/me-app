using App.Shared.Domain;

namespace App.Core.Domain.Common.Nodes
{
    public interface INodesRepository : IRepository<Node, int> 
    {
        Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default);
    }
}
