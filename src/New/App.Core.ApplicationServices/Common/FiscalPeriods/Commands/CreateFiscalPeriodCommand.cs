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
        private readonly IFiscalPeriodsRepository fiscalPeriodsRepository;

        public CreateFiscalPeriodCommandHandler(IFiscalPeriodsRepository fiscalPeriodsRepository)
        {
            this.fiscalPeriodsRepository = fiscalPeriodsRepository;
        }

        public override async Task<short> HandleAsync(CreateFiscalPeriodCommand command, CancellationToken cancellationToken = default)
        {
            (command.FromDate > command.ToDate).IfTrue().Throw(FiscalPeriodExceptions.InvalidDateRangeException);

            var titleIsDuplicate = await fiscalPeriodsRepository.TitleExistsAsync(command.Title, cancellationToken);
            titleIsDuplicate.IfTrue().Throw(FiscalPeriodExceptions.FiscalPeriodTitleConflictException);

            var hasOverlap = await fiscalPeriodsRepository.HasDateRangeOverlapAsync(command.FromDate, command.ToDate, cancellationToken);
            hasOverlap.IfTrue().Throw(FiscalPeriodExceptions.FiscalPeriodDateRangeConflictException);

            var id = await fiscalPeriodsRepository.GenerateNextIdAsync(cancellationToken);
            bool isOpening = !await fiscalPeriodsRepository.ExistsAnyPeriodAsync(cancellationToken);
            var FiscalPeriod = new FiscalPeriod(id, command.Title, command.FromDate, command.ToDate, isOpening, FiscalPeriodStatus.New);

            await fiscalPeriodsRepository.AddAsync(FiscalPeriod, cancellationToken);

            return id;
        }
    }
}
