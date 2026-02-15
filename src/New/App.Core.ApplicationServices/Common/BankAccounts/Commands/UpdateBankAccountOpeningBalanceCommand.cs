using App.Core.Domain.Common.BankAccounts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;
using App.Shared.Extensions;

namespace App.Core.ApplicationServices.Common.BankAccounts.Commands
{
    public class UpdateBankAccountOpeningBalanceCommand : ICommand 
    {
        public UpdateBankAccountOpeningBalanceCommand(int id, decimal openingBalance, int? version)
        {
            Id = id;
            OpeningBalance = openingBalance;
            Version = version;
        }

        public int Id { get; set; }
        public decimal OpeningBalance { get; set; }
        public int? Version { get; set; }
    }

    public class UpdateBankAccountOpeningBalanceCommandHandler : ApplicationCommandHandler<UpdateBankAccountOpeningBalanceCommand>
    {
        private readonly IBankAccountRepository bankAccountsRepository;

        public UpdateBankAccountOpeningBalanceCommandHandler(IBankAccountRepository bankAccountsRepository)
        {
            this.bankAccountsRepository = bankAccountsRepository;
        }

        public override async Task HandleAsync(UpdateBankAccountOpeningBalanceCommand command, CancellationToken cancellationToken = default)
        {
            var bankAccount = await bankAccountsRepository.FindOrThrowAsync(command.Id, cancellationToken);

            bankAccount.IfNull().Throw<NotFoundException>();

            bankAccount.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            bankAccount.UpdateOpeningBalance(FiscalPeriodId, command.OpeningBalance);
        }
    }
}
