using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Accounting.Accounts.Command
{
    public class UpdateAccountCommand : ICommand
    {
        public UpdateAccountCommand(long id, string code, string title, bool checkNormalBalance, int version)
        {
            Id = id;
            Code = code;
            Title = title;
            CheckNormalBalance = checkNormalBalance;
            Version = version;
        }
        public long Id { get; }
        public string Code { get; }
        public string Title { get; }
        public bool CheckNormalBalance { get; }
        public int Version { get; }
    }

}