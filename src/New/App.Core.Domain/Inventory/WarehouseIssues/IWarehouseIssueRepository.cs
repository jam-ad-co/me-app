using App.Shared.Domain;

namespace App.Core.Domain.Inventory.WarehouseIssues
{
    public interface IWarehouseIssueRepository : INumberedEntityRepository<WarehouseIssue, long>
    {
    }
}
