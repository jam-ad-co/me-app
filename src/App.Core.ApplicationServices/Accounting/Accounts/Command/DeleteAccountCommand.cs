using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Accounting.Accounts.Command
{
    public class DeleteAccountCommand : ICommand
    {
        public DeleteAccountCommand(long id)
        {
            Id = id;
        }

        public long Id { get; }
    }

}