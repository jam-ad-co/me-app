using App.Core.Domain.Events;
using App.Framework.Domain.Entities;

namespace App.Core.Domain.Units.Entities
{
    public class Unit : AggregateRoot<long>, IHaveNumberVersion
    {
        public Unit(long id, string title)
        {
            Id = id;
            Title = title;

            RaiseDomainEvent(new EntityCreated<Unit>(this));
        }

        public string Title { get; private set; }
        public int Version { get; private set; }

        public void Update(string name)
        {
            Title = name;

            RaiseDomainEvent(new EntityUpdated<Unit>(this));
        }

        public void Delete()
        {
            RaiseDomainEvent(new EntityDeleted<Unit>(this));
        }
    }
}
