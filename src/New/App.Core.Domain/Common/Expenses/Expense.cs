using App.Core.Domain.Common.DetailAccounts;

namespace App.Core.Domain.Common.Expenses
{
    public class Expense : DetailAccount
    {
        private Expense()
        {
        }

        public Expense(int id, string code, string title, bool isActive)
            : base(id, code, title, DetailAccountType.Expense, isActive)
        {
            RaiseCreatedEvent();
        }

        public new void Update(string code, string title, bool isActive)
        {
            base.Update(code, title, isActive);
            RaiseUpdatedEvent();
        }

        public new void Delete()
        {
            RaiseDeletedEvent();
        }
    }
}
