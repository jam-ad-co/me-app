using App.Core.Domain.Common.Banks;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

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
        private readonly IBanksRepository BanksRepository;

        public UpdateBankCommandHandler(IBanksRepository BanksRepository)
        {
            this.BanksRepository = BanksRepository;
        }

        public override async Task HandleAsync(UpdateBankCommand command, CancellationToken cancellationToken = default)
        {
            var bank = await BanksRepository.GetByIdAsync(command.Id, cancellationToken);

            bank.IfNull().Throw<NotFoundException>();

            bank.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            if (bank.Title != command.Title)
            {
                var titleExists = await BanksRepository.TitleExistsAsync(command.Title, cancellationToken);
                titleExists.IfTrue().Throw(BankExceptions.BankTitleConflictException);
            }

            bank.Update(command.Title);
        }
    }
}
