using App.Core.Domain.Units.Events;
using App.Framework.Domain.Entities;

namespace App.Core.Domain.Units.Entities
{
    public class Unit : AggregateRoot<long>
    {
        public Unit(long id, string title)
        {
            Id = id;
            Title = title;
            Version = 1;

            RaiseDomainEvent(new UnitCreated(Id, Title));
        }

        public string Title { get; private set; }
        public int Version { get; private set; }

        public void Update(string name)
        {
            Title = name;
            Version++;

            RaiseDomainEvent(new UnitUpdated(Id, Title));
        }

        public void Delete()
        {
            RaiseDomainEvent(new UnitDeleted(Id, Title));
        }
    }
}
