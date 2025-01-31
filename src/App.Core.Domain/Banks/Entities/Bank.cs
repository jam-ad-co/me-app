using App.Core.Domain.Events;
using App.Framework.Domain.Entities;

namespace App.Core.Domain.Banks.Entities
{
    public class Bank : AggregateRoot<long>, IHaveNumberVersion
    {
        public Bank(long id, string title)
        {
            Id = id;
            Title = title;

            RaiseDomainEvent(new EntityCreated<Bank>(this));
        }

        public string Title { get; private set; }
        public int Version { get; private set; }

        public void Update(string title)
        {
            Title = title;

            RaiseDomainEvent(new EntityUpdated<Bank>(this));
        }

        public void Delete()
        {
            RaiseDomainEvent(new EntityDeleted<Bank>(this));
        }
    }
}
