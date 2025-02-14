using App.Core.Domain.Accounting.Accounts.Entities;
using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Accounting.Accounts.Command
{
    public class CreateGroupAccountCommand : ICommand<long>
    {
        public CreateGroupAccountCommand(string code, string title, AccountType type, bool checkNormalBalance)
        {
            Code = code;
            Title = title;
            Type = type;
            CheckNormalBalance = checkNormalBalance;
        }

        public string Code { get; }
        public string Title { get; }
        public AccountType Type { get; }
        public bool CheckNormalBalance { get; }
    }
}
