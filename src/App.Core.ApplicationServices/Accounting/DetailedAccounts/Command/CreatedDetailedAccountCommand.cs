using App.Core.Domain.Accounting.DetailedAccounts.Entites;
using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Accounting.DetailedAccounts.Command
{
    public class CreatedDetailedAccountCommand : ICommand<long>
    {
        public CreatedDetailedAccountCommand(string code, string title, DetailedAccountType type, bool isActive)
        {
            Code = code;
            Title = title;
            Type = type;
            IsActive = isActive;
        }

        public string Code { get; set; }
        public string Title { get; set; }
        public DetailedAccountType Type { get; set; }
        public bool IsActive { get; set; }
    }
}
