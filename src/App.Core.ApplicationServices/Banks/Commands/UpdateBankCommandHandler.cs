using App.Core.Domain.Banks.Contracts;
using App.Core.Domain.Banks.Exceptions;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Throw;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Banks.Commands
{
    public class UpdateBankCommandHandler : CommandHandler<UpdateBankCommand>
    {
        private readonly IBanksRepository banksRepository;

        public UpdateBankCommandHandler(IBanksRepository banksRepository)
        {
            this.banksRepository = banksRepository;
        }

        public override async Task HandleAsync(UpdateBankCommand command, CancellationToken cancellationToken = default)
        {
            var bank = await banksRepository.GetAsync(command.Id, cancellationToken);

            bank.IfNull().Throw<NotFoundException>();

            (command.Version != bank.Version).IfTrue().Throw<ConcurrencyException>();

            var titleIsDuplicate = await banksRepository.TitleExistsAsync(bank.Id, command.Title, cancellationToken);
            titleIsDuplicate.IfTrue().Throw<BankTitleConlictException>();

            bank.Update(command.Title);
        }
    }
}
