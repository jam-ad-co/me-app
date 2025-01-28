using App.Core.Domain.Banks.Contracts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Throw;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Banks.Commands
{
    public class DeleteBankCommandHandler : CommandHandler<DeleteBankCommand>
    {
        private readonly IBanksRepository banksRepository;

        public DeleteBankCommandHandler(IBanksRepository banksRepository)
        {
            this.banksRepository = banksRepository;
        }

        public override async Task HandleAsync(DeleteBankCommand command, CancellationToken cancellationToken = default)
        {
            var bank = await banksRepository.GetAsync(command.Id, cancellationToken);

            bank.IfNull().Throw<NotFoundException>();

            bank.Delete();

            await banksRepository.RemoveAsync(bank, cancellationToken);
        }
    }
}
