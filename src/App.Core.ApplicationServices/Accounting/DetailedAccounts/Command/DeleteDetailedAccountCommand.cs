using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Accounting.DetailedAccounts.Command
{
    public class DeleteDetailedAccountCommand : ICommand
    {
        public DeleteDetailedAccountCommand(string id)
        {
            Id = id;
        }

        public string Id { get; set; }
    }
}
