using App.Core.Domain.Common.Banks;
using App.Framework.ApplicationServices;
using App.Shared.ApplicationsServices;
using App.Shared.Extensions;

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
        private readonly IBankRepository bankRepository;

        public DeleteBankCommandHandler(IBankRepository bankRepository)
        {
            this.bankRepository = bankRepository;
        }

        public override async Task HandleAsync(DeleteBankCommand command, CancellationToken cancellationToken = default)
        {
            var bank = await bankRepository.FindOrThrowAsync(command.Id, cancellationToken);

            bank.EnsureVersionUnchanged(command.Version);

            bank.Delete();

            await bankRepository.RemoveAsync(bank, cancellationToken);
        }
    }
}
