using App.Shared.Domain.Entites;

namespace App.Core.Domain.Common.Expenses
{
    public class Expense : VersionableAuditableApplicationAggregateRoot<Expense, int>, IHaveCode
    {
        public const int CodeMaxLength = 32;
        public const int TitleMaxLength = 256;

        private Expense()
        {
        }

        public Expense(int id, string code, string title, bool isActive)
        {
            Id = id;
            Code = code;
            Title = title;
            IsActive = isActive;

            RaiseCreatedEvent();
        }

        public string Code { get; private set; }
        public string Title { get; private set; }
        public bool IsActive { get; private set; }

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
