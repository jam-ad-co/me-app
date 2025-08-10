using App.Core.Domain.Common.FiscalPeriods;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.FiscalPeriods.Commands
{
    public class CreateFiscalPeriodCommand : ICommand<short>
    {
        public CreateFiscalPeriodCommand(string title, DateOnly fromDate, DateOnly toDate)
        {
            Title = title;
            FromDate = fromDate;
            ToDate = toDate;
        }

        public string Title { get; set; }
        public DateOnly FromDate { get; set; }
        public DateOnly ToDate { get; set; }
    }

    public class CreateFiscalPeriodCommandHandler : ApplicationCommandHandler<CreateFiscalPeriodCommand, short>
    {
        private readonly IFiscalPeriodsRepository FiscalPeriodsRepository;

        public CreateFiscalPeriodCommandHandler(IFiscalPeriodsRepository FiscalPeriodsRepository)
        {
            this.FiscalPeriodsRepository = FiscalPeriodsRepository;
        }

        public override async Task<short> HandleAsync(CreateFiscalPeriodCommand command, CancellationToken cancellationToken = default)
        {
            (command.FromDate > command.ToDate).IfTrue().Throw(FiscalPeriodExceptions.InvalidDateRangeException);

            var titleIsDuplicate = await FiscalPeriodsRepository.TitleExistsAsync(command.Title, cancellationToken);
            titleIsDuplicate.IfTrue().Throw(FiscalPeriodExceptions.FiscalPeriodTitleConflictException);

            var hasOverlap = await FiscalPeriodsRepository.HasDateRangeOverlapAsync(command.FromDate, command.ToDate, cancellationToken);
            hasOverlap.IfTrue().Throw(FiscalPeriodExceptions.FiscalPeriodDateRangeConflictException);

            var id = await FiscalPeriodsRepository.GenerateNextIdAsync(cancellationToken);
            var FiscalPeriod = new FiscalPeriod(id, command.Title, command.FromDate, command.ToDate, FiscalPeriodStatus.New);

            await FiscalPeriodsRepository.AddAsync(FiscalPeriod, cancellationToken);

            return id;
        }
    }
}
