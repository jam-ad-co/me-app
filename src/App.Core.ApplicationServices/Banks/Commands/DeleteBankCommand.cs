using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Banks.Commands
{
    public class DeleteBankCommand : ICommand
    {
        public DeleteBankCommand(long id)
        {
            Id = id;
        }

        public long Id { get; set; }
    }
}
