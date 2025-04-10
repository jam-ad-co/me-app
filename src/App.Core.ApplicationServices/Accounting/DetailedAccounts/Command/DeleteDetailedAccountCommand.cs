using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Accounting.DetailedAccounts.Command
{
    public class DeleteDetailedAccountCommand : ICommand
    {
        public DeleteDetailedAccountCommand(long id)
        {
            Id = id;
        }

        public long Id { get; set; }
    }
}
