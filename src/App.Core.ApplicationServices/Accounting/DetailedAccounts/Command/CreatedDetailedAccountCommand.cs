using App.Core.Domain.Accounting.DetailedAccounts.Entites;
using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Accounting.DetailedAccounts.Command
{
    public class CreatedDetailedAccountCommand : ICommand<string>
    {
        public CreatedDetailedAccountCommand(string id, string code, string title, DetailedAccountType type, bool isActive)
        {
            Id = id;
            Code = code;
            Title = title;
            Type = type;
            IsActive = isActive;
        }

        public string Id { get; }
        public string Code { get; set; }
        public string Title { get; set; }
        public DetailedAccountType Type { get; set; }
        public bool IsActive { get; set; }
    }
}
