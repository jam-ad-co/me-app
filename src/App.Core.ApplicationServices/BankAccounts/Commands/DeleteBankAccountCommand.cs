using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.BankAccounts.Commands
{
    public class DeleteBankAccountCommand : ICommand
    {
        public DeleteBankAccountCommand(string id)
        {
            Id = id;
        }

        public string Id { get; set; }
    }
}
