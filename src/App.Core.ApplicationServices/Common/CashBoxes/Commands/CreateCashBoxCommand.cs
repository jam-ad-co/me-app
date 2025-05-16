using App.Core.ApplicationsServices;
using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Common.CashBoxes;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.CashBoxes.Commands
{
    public class CreateCashBoxCommand : ICommand<short>
    {
        public CreateCashBoxCommand(string code, string title, bool isActive, decimal openingBalance, DateOnly openingDate)
        {
            Code = code;
            Title = title;
            IsActive = isActive;
            OpeningBalance = openingBalance;
            OpeningDate = openingDate;
        }

        public string Code { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }
        public decimal OpeningBalance { get; set; }
        public DateOnly OpeningDate { get; set; }
    }

    public class CreateCashBoxCommandHandler : ApplicationCommandHandler<CreateCashBoxCommand, short>
    {
        private readonly ICashBoxesRepository cashBoxesRepository;
        private readonly IDetailedAccountsRepository detailedAccountsRepository;

        public CreateCashBoxCommandHandler(ICashBoxesRepository cashBoxesRepository, IDetailedAccountsRepository detailedAccountsRepository)
        {
            this.cashBoxesRepository = cashBoxesRepository;
            this.detailedAccountsRepository = detailedAccountsRepository;
        }

        public override async Task<short> HandleAsync(CreateCashBoxCommand command, CancellationToken cancellationToken = default)
        {
            var codeIsDuplicate = await cashBoxesRepository.CodeExistsAsync(command.Code, cancellationToken);
            codeIsDuplicate.IfTrue().Throw(CashBoxesExceptions.CashBoxCodeConflictException);

            var titleIsDuplicate = await cashBoxesRepository.CodeExistsAsync(command.Code, cancellationToken);
            titleIsDuplicate.IfTrue().Throw(CashBoxesExceptions.CashBoxTitleConflictException);

            var id = await cashBoxesRepository.GenerateNextIdAsync(cancellationToken);
            var detailedAccountId = await detailedAccountsRepository.GenerateNextIdAsync(cancellationToken);
            id = (short)detailedAccountId; 
            var cashBox = new CashBox(id, command.Code, command.Title, command.IsActive, detailedAccountId, FinancialPeriodId, command.OpeningBalance, command.OpeningDate);

            await cashBoxesRepository.AddAsync(cashBox, cancellationToken);

            return id;
        }
    }
}
