using App.Core.Domain.Common.Banks;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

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
        private readonly IBanksRepository banksRepository;

        public CreateBankCommandHandler(IBanksRepository banksRepository)
        {
            this.banksRepository = banksRepository;
        }

        public override async Task<short> HandleAsync(CreateBankCommand command, CancellationToken cancellationToken = default)
        {
            var titileExists = await banksRepository.TitleExistsAsync(command.Title, cancellationToken);
            titileExists.IfTrue().Throw(BankExceptions.BankTitleConflictException);

            var id = await banksRepository.GenerateNextIdAsync(cancellationToken);
            var Bank = new Bank(id, command.Title);

            await banksRepository.AddAsync(Bank, cancellationToken);

            return id;
        }
    }
}
