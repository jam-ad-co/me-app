using App.Core.Domain.Entites;

namespace App.Core.Domain.Categories.Entities
{
    public class Category : BaseAggregateRoot<Category>
    {
        public Category(long id, string title, CategoryType type)
        {
            Id = id;
            Title = title;
            Type = type;

            RaiseCreatedEvent();
        }

        public string Title { get; private set; }
        public CategoryType Type { get; private set; }

        public void Update(string title, CategoryType type)
        {
            Title = title;
            Type = type;

            RaiseUpdatedEvent();
        }

        public void Delete()
        {
            Delete();
        }
    }
}
