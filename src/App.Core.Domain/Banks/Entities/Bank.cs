using App.Core.Domain.Banks.Events;
using App.Framework.Domain.Entities;

namespace App.Core.Domain.Banks.Entities
{
    public class Bank : AggregateRoot<long>
    {
        public Bank(long id, string title)
        {
            Id = id;
            Title = title;
            Version = 1;

            RaiseDomainEvent(new OrderCreated(Id, Title));
        }

        public string Title { get; private set; }
        public int Version { get; private set; }

        public void Update(string title) 
        {
            Title = title;
            Version++;

            RaiseDomainEvent(new OrderUpdated(Id, Title));
        }

        public void Delete() 
        {
            RaiseDomainEvent(new OrderDeleted(Id, Title));
        }
    }
}
