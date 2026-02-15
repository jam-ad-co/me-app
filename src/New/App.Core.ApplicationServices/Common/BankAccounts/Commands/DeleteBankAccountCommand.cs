using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Common.DetailAccounts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;
using App.Shared.Extensions;

namespace App.Core.ApplicationServices.Common.BankAccounts.Commands
{
    public class DeleteBankAccountCommand : ICommand
    {
        public DeleteBankAccountCommand(int id, int? version)
        {
            Id = id;
            Version = version;
        }

        public int Id { get; set; }
        public int? Version { get; set; }
    }

    public class DeleteBankAccountCommandHandler : ApplicationCommandHandler<DeleteBankAccountCommand>
    {
        private readonly IBankAccountRepository bankAccountRepository;

        public DeleteBankAccountCommandHandler(IBankAccountRepository bankAccountRepository)
        {
            this.bankAccountRepository = bankAccountRepository;
        }

        public override async Task HandleAsync(DeleteBankAccountCommand command, CancellationToken cancellationToken = default)
        {
            var bankAccount = await bankAccountRepository.FindOrThrowAsync(command.Id, cancellationToken);
            
            bankAccount.EnsureVersionUnchanged(command.Version);

            bankAccount.Delete();

            await bankAccountRepository.RemoveAsync(bankAccount, cancellationToken);
        }
    }
}
