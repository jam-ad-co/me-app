using App.Core.Domain.Common.BankAccounts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.BankAccounts
{
    public class DeleteBankAccountCommand : ICommand
    {
        public DeleteBankAccountCommand(short id)
        {
            Id = id;
        }

        public short Id { get; set; }
    }

    public class DeleteBankAccountCommandHandler : CommandHandler<DeleteBankAccountCommand>
    {
        private readonly IBankAccountsRepository banksRepository;

        public DeleteBankAccountCommandHandler(IBankAccountsRepository banksRepository)
        {
            this.banksRepository = banksRepository;
        }

        public override async Task HandleAsync(DeleteBankAccountCommand command, CancellationToken cancellationToken = default)
        {
            var bank = await banksRepository.GetAsync(command.Id, cancellationToken);
            bank.IfNull().Throw<NotFoundException>();

            bank.Delete();

            await banksRepository.RemoveAsync(bank);
        }
    }
}
