using App.Core.Domain.Common.FinancialPeriods;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.FinancialPeriods.Commands
{
    public class CreateFinancialPeriodCommand : ICommand<short>
    {
        public CreateFinancialPeriodCommand(string title, DateOnly fromDate, DateOnly toDate)
        {
            Title = title;
            FromDate = fromDate;
            ToDate = toDate;
        }

        public string Title { get; set; }
        public DateOnly FromDate { get; set; }
        public DateOnly ToDate { get; set; }
    }

    public class CreateFinancialPeriodCommandHandler : ApplicationCommandHandler<CreateFinancialPeriodCommand, short>
    {
        private readonly IFinancialPeriodsRepository financialPeriodsRepository;

        public CreateFinancialPeriodCommandHandler(IFinancialPeriodsRepository financialPeriodsRepository)
        {
            this.financialPeriodsRepository = financialPeriodsRepository;
        }

        public override async Task<short> HandleAsync(CreateFinancialPeriodCommand command, CancellationToken cancellationToken = default)
        {
            (command.FromDate > command.ToDate).IfTrue().Throw(FinancialPeriodExceptions.InvalidDateRangeException);

            var titleIsDuplicate = await financialPeriodsRepository.TitleExistsAsync(command.Title, cancellationToken);
            titleIsDuplicate.IfTrue().Throw(FinancialPeriodExceptions.FinancialPeriodTitleConflictException);

            var hasOverlap = await financialPeriodsRepository.HasDateRangeOverlapAsync(command.FromDate, command.ToDate, cancellationToken);
            hasOverlap.IfTrue().Throw(FinancialPeriodExceptions.FinancialPeriodDateRangeConflictException);

            var id = await financialPeriodsRepository.GenerateNextIdAsync(cancellationToken);
            var financialPeriod = new FinancialPeriod(id, command.Title, command.FromDate, command.ToDate, FinancialPeriodStatus.New);

            await financialPeriodsRepository.AddAsync(financialPeriod, cancellationToken);

            return id;
        }
    }
}
