namespace App.Core.Domain.Common.Items
{
    public interface IItemsRepository : IRepository<Item, int>
    {
        Task<bool> TitleExistsAsync(string title, CancellationToken cancellationToken = default);
        Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default);
        Task<bool> CodeExistsAsync(int currentId, string newCode, CancellationToken cancellationToken = default);
    }
}
