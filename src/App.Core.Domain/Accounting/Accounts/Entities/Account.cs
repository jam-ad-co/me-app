using App.Core.Domain.Entites;
using App.Framework.Exceptions;
using App.Framework.Extensions.Enums;
using App.Framework.Validation.Throw;

namespace App.Core.Domain.Accounting.Accounts.Entities
{
    public class Account : BaseAggregateRoot<Account>
    {
        private List<Account> children = [];

        public Account(long id, string code, string title, AccountType type,bool checkNormalBalance)
        {
            Id = id;
            ParentId = null;
            Code = code;
            Title = title;
            Type = type;
            Level = AccountLevel.Group;
            NormalBalance = type.Get<NormalBalanceAttribute>().NormalBalance;
            CheckNormalBalance = checkNormalBalance;

            RaiseCreatedEvent();
        }

        public long? ParentId { get;  private set; }
        public string Code { get; private set; }
        public string Title { get; private set; }
        public AccountType Type { get; private set; }
        public AccountLevel Level { get; private set; }
        public AccountNormalBalance NormalBalance { get; private set; }
        public bool CheckNormalBalance { get; private set; }

        public Account Parent { get; set; }
        public IReadOnlyList<Account> Children => children;

        public Account AddChild(long id, string code, string title, bool checkNormalBalance)
        {
            var accountIsSubsidiary = Level == AccountLevel.Subsidiary;
            accountIsSubsidiary.IfTrue().Throw(Exceptions.SubsidiaryAccountCannotHaveChildrenException);

            var childLevel = Level switch
            {
                AccountLevel.Group => AccountLevel.General,
                AccountLevel.General => AccountLevel.Subsidiary,
                _ => throw new UnprocessableEntityException()
            };

            var child = new Account(id, code, title, Type, checkNormalBalance)
            {
                ParentId = Id,
                Level = childLevel
            };

            children.Add(child);

            return child;
        }

        public void Update(string code, string title, bool checkNormalBalance)
        {
            Code = code;
            Title = title;
            CheckNormalBalance = checkNormalBalance;

            RaiseUpdatedEvent();
        }

        public void Delete()
        {
            children.IfAny().Throw(Exceptions.AccountHasChildrenException);

            RaiseDeletedEvent();
        }
    }
}
