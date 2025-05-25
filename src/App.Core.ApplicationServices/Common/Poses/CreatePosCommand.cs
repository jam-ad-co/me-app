using App.Core.ApplicationsServices;
using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Common.FinancialPeriods;
using App.Core.Domain.Common.Poses;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.Poses
{
    public class CreatePosCommand : ICommand<short>
    {
        public CreatePosCommand(string code, string terminalNumber, bool isActive, short bankAccountId)
        {
            Code = code;
            TerminalNumber = terminalNumber;
            IsActive = isActive;
            BankAccountId = bankAccountId;
        }

        public string Code { get; set; }
        public string TerminalNumber { get; set; }
        public bool IsActive { get; set; }
        public short BankAccountId { get; set; }
    }

    public class CreatePosCommandHandler : ApplicationCommandHandler<CreatePosCommand, short>
    {
        private readonly IPosesRepository posesRepository;
        private readonly IDetailedAccountsRepository detailedAccountsRepository;
        private readonly IBankAccountsRepository banksRepository;
        private readonly IFinancialPeriodsRepository financialPeriodsRepository;

        public CreatePosCommandHandler(IPosesRepository posesRepository,
            IDetailedAccountsRepository detailedAccountsRepository,
            IBankAccountsRepository banksRepository,
            IFinancialPeriodsRepository financialPeriodsRepository)
        {
            this.posesRepository = posesRepository;
            this.detailedAccountsRepository = detailedAccountsRepository;
            this.banksRepository = banksRepository;
            this.financialPeriodsRepository = financialPeriodsRepository;
        }

        public override async Task<short> HandleAsync(CreatePosCommand command, CancellationToken cancellationToken = default)
        {
            var bank = await banksRepository.GetAsync(command.BankAccountId, cancellationToken);
            bank.IfNull().Throw(BankAccountExceptions.InvalidBankException);

            var codeIsDuplicate = await posesRepository.CodeExistsAsync(command.Code, cancellationToken);
            codeIsDuplicate.IfTrue().Throw(PosExceptions.PosCodeConflictException);

            var titleIsDuplicate = await posesRepository.TerminalNumberExistsAsync(command.TerminalNumber, cancellationToken);
            titleIsDuplicate.IfTrue().Throw(PosExceptions.PosTitleConflictException);

            var financialPeriod = await financialPeriodsRepository.GetAsync(FinancialPeriodId, cancellationToken);
            var id = await posesRepository.GenerateNextIdAsync(cancellationToken);
            var detailedAccountId = await detailedAccountsRepository.GenerateNextIdAsync(cancellationToken);
            id = (short)detailedAccountId;

            var pos = new Pos(id, command.Code, command.TerminalNumber, command.IsActive, command.BankAccountId, detailedAccountId, financialPeriod);

            await posesRepository.AddAsync(pos, cancellationToken);

            return id;
        }
    }
}
