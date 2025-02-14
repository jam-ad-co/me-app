using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Accounting.Accounts.Command
{
    public class CreateChildAccountCommand : ICommand<long>
    {
        public CreateChildAccountCommand(long parentId, string code, string title, bool checkNormalBalance)
        {
            ParentId = parentId;
            Code = code;
            Title = title;
            CheckNormalBalance = checkNormalBalance;
        }

        public long ParentId { get; }
        public string Code { get; }
        public string Title { get; }
        public bool CheckNormalBalance { get; }
    }

}
