using App.Core.Domain.Common.CashDesks;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.CashDesks.Commands
{
    public class CreateCashDeskCommand : ICommand<int>
    {
        public CreateCashDeskCommand(string code, string title, bool isActive)
        {
            Code = code;
            Title = title;
            IsActive = isActive;
        }

        public string Code { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateCashDeskCommandHandler : ApplicationCommandHandler<CreateCashDeskCommand, int>
    {
        private readonly ICashDesksRepository cashDesksRepository;

        public CreateCashDeskCommandHandler(ICashDesksRepository cashDesksRepository)
        {
            this.cashDesksRepository = cashDesksRepository;
        }

        public override async Task<int> HandleAsync(CreateCashDeskCommand command, CancellationToken cancellationToken = default)
        {
            var codeIsDuplicate = await cashDesksRepository.CodeExistsAsync(command.Code, cancellationToken);
            codeIsDuplicate.IfTrue().Throw(CashDeskExceptions.CashBoxCodeConflictException);

            var titleIsDuplicate = await cashDesksRepository.TitleExistsAsync(command.Code, cancellationToken);
            titleIsDuplicate.IfTrue().Throw(CashDeskExceptions.CashBoxTitleConflictException);

            var id = await cashDesksRepository.GenerateNextIdAsync(cancellationToken);
            var cashDesk = new CashDesk(id, command.Code, command.Title, command.IsActive);

            await cashDesksRepository.AddAsync(cashDesk, cancellationToken);

            return id;
        }
    }
}
