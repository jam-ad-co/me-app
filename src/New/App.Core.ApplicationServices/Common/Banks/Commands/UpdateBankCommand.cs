using App.Core.Domain.Common.Banks;
using App.Framework.ApplicationServices;
using App.Shared.ApplicationsServices;
using App.Shared.Extensions;

namespace App.Core.ApplicationServices.Common.Banks.Commands
{
    public class UpdateBankCommand : ICommand
    {
        public UpdateBankCommand(short id, string title, int? version)
        {
            Id = id;
            Title = title;
            Version = version;
        }

        public short Id { get; set; }
        public string Title { get; set; }
        public int? Version { get; set; }
    }

    public class UpdateBankCommandHandler : ApplicationCommandHandler<UpdateBankCommand>
    {
        private readonly IBankRepository bankRepository;

        public UpdateBankCommandHandler(IBankRepository bankRepository)
        {
            this.bankRepository = bankRepository;
        }

        public override async Task HandleAsync(UpdateBankCommand command, CancellationToken cancellationToken = default)
        {
            var bank = await bankRepository.FindOrThrowAsync(command.Id, cancellationToken);

            bank.EnsureVersionUnchanged(command.Version);

            if(bank.TitleChanged(command.Title))
                await bankRepository.EnsureTitleIsUniqueAsync(command.Title, cancellationToken);

            bank.Update(command.Title);
        }
    }
}
