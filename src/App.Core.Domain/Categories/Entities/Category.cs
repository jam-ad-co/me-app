using App.Core.Domain.Events;
using App.Framework.Domain.Entities;

namespace App.Core.Domain.Categories.Entities
{
    public class Category : AggregateRoot<long>, IHaveNumberVersion
    {
        public Category(long id, string title, CategoryType type)
        {
            Id = id;
            Title = title;
            Type = type;

            RaiseDomainEvent(new EntityCreated<Category>(this));
        }

        public string Title { get; private set; }
        public CategoryType Type { get; private set; }
        public int Version { get; private set; }

        public void Update(string title, CategoryType type)
        {
            Title = title;
            Type = type;

            RaiseDomainEvent(new EntityUpdated<Category>(this));
        }

        public void Delete()
        {
            RaiseDomainEvent(new EntityDeleted<Category>(this));
        }
    }
}
