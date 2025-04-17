using App.Core.Domain.Entites;

namespace App.Core.Domain.Accounting.DetailedAccounts
{
    public class DetailedAccount : ApplicationAggregateRoot<DetailedAccount, int>
    {
        public const int CodeMaxLength = 32;
        public const int TitleMaxLength = 256;

        public DetailedAccount(int id, string code, string title, DetailedAccountType type, bool isActive, long referenceId)
        {
            Id = id;
            Code = code;
            Title = title;
            Type = type;
            IsActive = isActive;
            ReferenceId = referenceId;

            RaiseCreatedEvent();
        }

        public string Code { get; private set; }
        public string Title { get; private set; }
        public DetailedAccountType Type { get; private set; }
        public bool IsActive { get; private set; }
        public long ReferenceId { get; private set; }

        public void Update(string code, string title, bool isActive)
        {
            Code = code;
            Title = title;
            IsActive = isActive;

            RaiseUpdatedEvent();
        }

        public void Delete()
        {
            RaiseDeletedEvent();
        }
    }
}
