using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.BankAccounts.Commands
{
    public class DeleteBankAccountCommand : ICommand
    {
        public DeleteBankAccountCommand(long id)
        {
            Id = id;
        }

        public long Id { get; set; }
    }
}
