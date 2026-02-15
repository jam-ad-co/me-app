using App.Core.Domain.Treasury.PayableChecks;
using App.Core.Domain.Treasury.PayableCheckTransactions;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Treasury.PayableChecks.Commands
{
    public class DeletePayableCheckTransactionCommand : ICommand
    {
        public DeletePayableCheckTransactionCommand(long payableCheckId, long payableCheckTransactionId)
        {
            PayableCheckId = payableCheckId;
            PayableCheckTransactionId = payableCheckTransactionId;
        }

        public long PayableCheckId { get; set; }
        public long PayableCheckTransactionId { get; set; }
    }

    public class DeletePayableCheckTransactionCommandHandler : ApplicationCommandHandler<DeletePayableCheckTransactionCommand>
    {
        private readonly IPayableCheckRepository payableCheckRepository;
        private readonly IPayableCheckTransactionRepository payableCheckTransactionRepository;

        public DeletePayableCheckTransactionCommandHandler(IPayableCheckRepository payableCheckRepository,
            IPayableCheckTransactionRepository payableCheckTransactionRepository)
        {
            this.payableCheckRepository = payableCheckRepository;
            this.payableCheckTransactionRepository = payableCheckTransactionRepository;
        }

        public override async Task HandleAsync(DeletePayableCheckTransactionCommand command, CancellationToken cancellationToken = default)
        {
            var check = await payableCheckRepository.FindByIdAsync(command.PayableCheckId, cancellationToken);
            var transaction = await payableCheckTransactionRepository.FindByIdAsync(command.PayableCheckTransactionId, cancellationToken);
            if (check == null
                || transaction == null)
                throw new NotFoundException();

            check.DeleteTransaction(transaction);

            await payableCheckTransactionRepository.RemoveAsync(transaction, cancellationToken);
        }
    }
}
