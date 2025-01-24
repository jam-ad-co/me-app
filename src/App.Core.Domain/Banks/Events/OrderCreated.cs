using App.Framework.Domain.DomainEvents;

namespace App.Core.Domain.Banks.Events
{
    public class OrderCreated : IDomainEvent
    {
        public OrderCreated(long id, string title)
        {
            Id = id;
            Title = title;
        }

        public long Id { get; set; }
        public string Title { get; set; }
    }
}
