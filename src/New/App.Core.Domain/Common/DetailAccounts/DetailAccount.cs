using App.Shared.Domain.Entites;

namespace App.Core.Domain.Common.DetailAccounts
{
    public abstract class DetailAccount : VersionableAuditableApplicationAggregateRoot<DetailAccount, int>, 
        IHaveCode,
        IHaveTitle
    {
        public const int CodeMaxLength = 32;
        public const int TitleMaxLength = 256;

        protected DetailAccount()
        {
        }

        protected DetailAccount(int id, string code, string title, DetailAccountType type, bool isActive)
        {
            Id = id;
            Code = code;
            Title = title;
            Type = type;
            IsActive = isActive;

            RaiseCreatedEvent();
        }

        public string Code { get; private set; }
        public string Title { get; private set; }
        public DetailAccountType Type { get; private set; }
        public bool IsActive { get; private set; }

        protected void Update(string code, string title, bool isActive)
        {
            Code = code;
            Title = title;
            IsActive = isActive;

            RaiseUpdatedEvent();
        }

        protected void Delete()
        {
            RaiseDeletedEvent();
        }
    }
}
