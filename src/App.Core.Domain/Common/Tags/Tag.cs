using App.Core.Domain.Entites;

namespace App.Core.Domain.Common.Tags
{
    public class Tag : AuditableVersionedApplicationAggregateRoot<Tag, int>
    {
        public const int TitleMaxLength = 256;

        public Tag(int id, string title)
        {
            Id = id;
            Title = title;

            RaiseCreatedEvent();
        }

        public string Title { get; private set; }

        public void Update(string title) 
        {
            Title = title;

            RaiseUpdatedEvent();
        }

        public void Delete() 
        {
            RaiseDeletedEvent();
        }
    }
}
