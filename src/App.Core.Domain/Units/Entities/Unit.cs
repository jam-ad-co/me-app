using App.Core.Domain.Entites;

namespace App.Core.Domain.Units.Entities
{
    public class Unit : VersionedApplicationAggregateRoot<Unit, long>
    {
        public Unit(long id, string title)
        {
            Id = id;
            Title = title;

            RaiseCreatedEvent();
        }

        public string Title { get; private set; }

        public void Update(string name)
        {
            Title = name;

            RaiseUpdatedEvent();
        }

        public void Delete()
        {
            RaiseDeletedEvent();
        }
    }
}
