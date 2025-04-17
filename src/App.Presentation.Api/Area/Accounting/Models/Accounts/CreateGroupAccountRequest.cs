using App.Core.Domain.Accounting.Accounts;

namespace App.Presentation.Api.Area.Accounting.Models.Accounts
{
    public class CreateGroupAccountRequest
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public AccountType Type { get; set; }
        public bool CheckNormalBalance { get; set; }
    }

}
