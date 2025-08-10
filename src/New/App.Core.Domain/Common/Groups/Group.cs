using App.Shared.Domain.Entites;

namespace App.Core.Domain.Common.Groups
{
    public class Group : VersionableAuditableApplicationAggregateRoot<Group, short>
    {
        public const int TitleMaxLength = 256;

        private Group()
        {
        }   

        public Group(short id, string title, GroupType type)
        {
            Id = id;
            Title = title;
            Type = type;

            RaiseCreatedEvent();
        }

        public string Title { get; private set; }
        public GroupType Type { get; private set; }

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
