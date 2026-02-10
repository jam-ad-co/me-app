using App.Core.Domain.Common.Banks;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.Banks.Commands
{
    public class DeleteBankCommand : ICommand
    {
        public DeleteBankCommand(short id, int? version)
        {
            Id = id;
            Version = version;
        }

        public short Id { get; set; }
        public int? Version { get; set; }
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
            var bank = await banksRepository.GetByIdAsync(command.Id, cancellationToken);

            bank.IfNull().Throw<NotFoundException>();

            bank.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            bank.Delete();

            await banksRepository.RemoveAsync(bank, cancellationToken);
        }
    }
}
