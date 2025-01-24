using App.Core.Domain.Banks.Contracts;
using App.Core.Domain.Banks.Exceptions;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;

namespace App.Core.ApplicationServices.Banks.Update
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
            var bank = await banksRepository.FindAsync(command.Id);

            if (bank is null)
                throw new NotFoundException();

            if (bank.Version != command.Version)
                throw new ConcurrencyException();

            var conflictedBank = await banksRepository.FindAsync(command.Title);
            if (conflictedBank is not null
                && conflictedBank.Id != bank.Id)
                throw new BankTitleConlictException();


            bank.Update(command.Title);
        }
    }
}
