using App.Shared.Domain.Entites;

namespace App.Core.Domain.Common.Banks
{
    public class Bank : VersionableAuditableApplicationAggregateRoot<Bank, short>, IHaveTitle
    {
        public const int TitleMaxLength = 256;

        private Bank()
        {
        }

        public Bank(short id, string title)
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
