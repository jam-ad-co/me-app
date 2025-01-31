using App.Core.Domain.Categories.Entities;

namespace App.Core.Domain.Categories.Contracts
{
    public interface ICategoriesRepository : IRepository<Category, long>
    {
        Task<bool> TitleAndTypeExistsAsync(string title, CategoryType type, CancellationToken cancellationToken = default);
        Task<bool> TitleAndTypeExistsAsync(long currentId, string newTitle, CategoryType newType, CancellationToken cancellationToken = default);
    }

}
