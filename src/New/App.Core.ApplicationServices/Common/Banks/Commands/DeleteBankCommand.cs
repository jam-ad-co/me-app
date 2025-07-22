using App.Core.Domain.Common.Banks;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.Banks.Commands
{
    public class DeleteBankCommand : ICommand
    {
        public DeleteBankCommand(short id)
        {
            Id = id;
        }

        public short Id { get; set; }
    }

    public class DeleteBankCommandHandler : ApplicationCommandHandler<DeleteBankCommand>
    {
        private readonly IBanksRepository banksRepository;

        public DeleteBankCommandHandler(IBanksRepository banksRepository)
        {
            this.banksRepository = banksRepository;
        }

        public override async Task HandleAsync(DeleteBankCommand command, CancellationToken cancellationToken = default)
        {
            var Bank = await banksRepository.GetAsync(command.Id, cancellationToken);

            Bank.IfNull().Throw<NotFoundException>();

            Bank.Delete();

            await banksRepository.RemoveAsync(Bank, cancellationToken);
        }
    }
}
