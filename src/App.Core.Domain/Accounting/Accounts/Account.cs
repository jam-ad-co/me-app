using App.Core.Domain.Entites;
using App.Framework.Exceptions;
using App.Framework.Extensions.Enums;
using App.Framework.Validation.Throw;

namespace App.Core.Domain.Accounting.Accounts
{
    public class Account : AuditableVersionedApplicationAggregateRoot<Account, short>
    {
        public const int CodeMaxLength = 32;
        public const int TitleMaxLength = 256;

        private List<Account> children = [];

        public Account(short id, string code, string title, AccountType type, bool checkNormalBalance)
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

        public short? ParentId { get; private set; }
        public string Code { get; private set; }
        public string Title { get; private set; }
        public AccountType Type { get; private set; }
        public AccountLevel Level { get; private set; }
        public AccountNormalBalance NormalBalance { get; private set; }
        public bool CheckNormalBalance { get; private set; }
        public Account Parent { get; set; }
        public IReadOnlyList<Account> Children => children;

        public Account AddChild(short id, string code, string title, bool checkNormalBalance)
        {
            var accountIsSubsidiary = Level == AccountLevel.Subsidiary;
            accountIsSubsidiary.IfTrue().Throw(AccountExceptions.SubsidiaryAccountCannotHaveChildrenException);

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
            children.IfAny().Throw(AccountExceptions.AccountHasChildrenException);

            RaiseDeletedEvent();
        }
    }
}
