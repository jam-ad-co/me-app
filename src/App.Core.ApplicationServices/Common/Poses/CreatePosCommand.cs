using App.Core.ApplicationsServices;
using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Common.Banks;
using App.Core.Domain.Common.FinancialPeriods;
using App.Core.Domain.Common.Poses;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.Poses
{
    public class CreatePosCommand : ICommand<short>
    {
        public CreatePosCommand(string code, string terminalNumber, bool isActive, short bankId)
        {
            Code = code;
            TerminalNumber = terminalNumber;
            IsActive = isActive;
            BankId = bankId;
        }

        public string Code { get; set; }
        public string TerminalNumber { get; set; }
        public bool IsActive { get; set; }
        public short BankId { get; set; }
    }

    public class CreatePosCommandHandler : ApplicationCommandHandler<CreatePosCommand, short>
    {
        private readonly IPosesRepository posesRepository;
        private readonly IDetailedAccountsRepository detailedAccountsRepository;
        private readonly IBanksRepository banksRepository;
        private readonly IFinancialPeriodsRepository financialPeriodsRepository;

        public CreatePosCommandHandler(IPosesRepository posesRepository,
            IDetailedAccountsRepository detailedAccountsRepository,
            IBanksRepository banksRepository,
            IFinancialPeriodsRepository financialPeriodsRepository)
        {
            this.posesRepository = posesRepository;
            this.detailedAccountsRepository = detailedAccountsRepository;
            this.banksRepository = banksRepository;
            this.financialPeriodsRepository = financialPeriodsRepository;
        }

        public override async Task<short> HandleAsync(CreatePosCommand command, CancellationToken cancellationToken = default)
        {
            var bank = await banksRepository.GetAsync(command.BankId, cancellationToken);
            bank.IfNull().Throw(BankExceptions.InvalidBankException);

            var codeIsDuplicate = await posesRepository.CodeExistsAsync(command.Code, cancellationToken);
            codeIsDuplicate.IfTrue().Throw(PosExceptions.PosCodeConflictException);

            var titleIsDuplicate = await posesRepository.TerminalNumberExistsAsync(command.TerminalNumber, cancellationToken);
            titleIsDuplicate.IfTrue().Throw(PosExceptions.PosTitleConflictException);

            var financialPeriod = await financialPeriodsRepository.GetAsync(FinancialPeriodId, cancellationToken);
            var id = await posesRepository.GenerateNextIdAsync(cancellationToken);
            var detailedAccountId = await detailedAccountsRepository.GenerateNextIdAsync(cancellationToken);
            id = (short)detailedAccountId;

            var pos = new Pos(id, command.Code, command.TerminalNumber, command.IsActive, command.BankId, detailedAccountId, financialPeriod);

            await posesRepository.AddAsync(pos, cancellationToken);

            return id;
        }
    }
}
