using App.Core.Domain.Treasury.PayableChecks;
using App.Core.Domain.Treasury.PayableCheckTransactions;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Shared.ApplicationsServices;
using App.Shared.Extensions;

namespace App.Core.ApplicationServices.Treasury.PayableChecks.Commands
{
    public class ReturnPayableCheckCommand : ICommand<long>
    {
        public ReturnPayableCheckCommand(long payableCheckId, long number, string secondaryNumber,
            DateOnly issueDate, string description)
        {
            PayableCheckId = payableCheckId;
            Number = number;
            SecondaryNumber = secondaryNumber;
            IssueDate = issueDate;
            Description = description;
        }

        public long PayableCheckId { get; set; }
        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public DateOnly IssueDate { get; set; }
        public string Description { get; set; }
    }

    public class ReturnPayableCheckCommandHandler : ApplicationCommandHandler<ReturnPayableCheckCommand, long>
    {
        private readonly IPayableCheckRepository payableCheckRepository;
        private readonly IPayableCheckTransactionRepository payableCheckTransactionRepository;

        public ReturnPayableCheckCommandHandler(IPayableCheckRepository payableCheckRepository,
            IPayableCheckTransactionRepository payableCheckTransactionRepository)
        {
            this.payableCheckRepository = payableCheckRepository;
            this.payableCheckTransactionRepository = payableCheckTransactionRepository;
        }

        public override async Task<long> HandleAsync(ReturnPayableCheckCommand command, CancellationToken cancellationToken = default)
        {
            var payableCheck = await payableCheckRepository.FindByIdAsync(command.PayableCheckId, cancellationToken);
            if (payableCheck == null)
                throw new NotFoundException();

            command.Number = await payableCheckTransactionRepository.ValidateOrGenerateNumber(FiscalPeriodId, command.Number, cancellationToken);
            var id = await payableCheckTransactionRepository.GenerateNextIdAsync(cancellationToken);

            var transaction = payableCheck.Return(id, command.Number, command.SecondaryNumber,
                command.IssueDate, command.Description, FiscalPeriodId);

            await payableCheckTransactionRepository.AddAsync(transaction, cancellationToken);
            return id;
        }
    }
}
