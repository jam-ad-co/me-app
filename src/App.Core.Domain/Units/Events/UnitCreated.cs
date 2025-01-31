using App.Framework.Domain.DomainEvents;

namespace App.Core.Domain.Units.Events
{
    internal class UnitCreated : IDomainEvent
    {
        public UnitCreated(long id, string title)
        {
            Id = id;
            Title = title;
        }

        public long Id { get; }
        public string Title { get; }
    }
}