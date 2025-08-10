using App.Shared.Domain.Entites;

namespace App.Core.Domain.Common.Units
{
    public class Unit : VersionableAuditableApplicationAggregateRoot<Unit, short>
    {
        public const int TitleMaxLength = 256;

        private Unit() 
        {
        }

        public Unit(short id, string title)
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
