using App.Core.Domain.Accounting.DetailedAccounts.Entites;
using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Accounting.DetailedAccounts.Command
{
    public class UpdateDetailedAccountCommand : ICommand
    {
        public UpdateDetailedAccountCommand(string id, string code, string title, DetailedAccountType type, bool isActive, int version)
        {
            Id = id;
            Code = code;
            Title = title;
            Type = type;
            IsActive = isActive;
            Version = version;
        }

        public string Id { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public DetailedAccountType Type { get; set; }
        public bool IsActive { get; set; }
        public int Version { get; set; }
    }
}
