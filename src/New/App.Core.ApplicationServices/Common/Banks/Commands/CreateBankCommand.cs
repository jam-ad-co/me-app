using App.Core.Domain.Common.Banks;
using App.Framework.ApplicationServices;
using App.Shared.ApplicationsServices;
using App.Shared.Extensions;

namespace App.Core.ApplicationServices.Common.Banks.Commands
{
    public class CreateBankCommand : ICommand<short>
    {
        public CreateBankCommand(string title)
        {
            Title = title;
        }

        public string Title { get; set; }
    }

    public class CreateBankCommandHandler : ApplicationCommandHandler<CreateBankCommand, short>
    {
        private readonly IBankRepository bankRepository;

        public CreateBankCommandHandler(IBankRepository bankRepository)
        {
            this.bankRepository = bankRepository;
        }

        public override async Task<short> HandleAsync(CreateBankCommand command, CancellationToken cancellationToken = default)
        {
            await bankRepository.EnsureTitleIsUniqueAsync(command.Title, cancellationToken);

            var id = await bankRepository.GenerateNextIdAsync(cancellationToken);
            var Bank = new Bank(id, command.Title);

            await bankRepository.AddAsync(Bank, cancellationToken);

            return id;
        }
    }
}
