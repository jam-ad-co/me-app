using App.Core.ApplicationsServices;
using App.Core.Domain.Common.TransactionHistories;
using App.Core.Domain.Treasury.Receipts;
using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Common.TransactionHistories.Commands
{
    public class DeleteReceiptTransactionHistoriesCommand : ICommand
    {
        public DeleteReceiptTransactionHistoriesCommand(Receipt receipt)
        {
            Receipt = receipt;
        }

        public Receipt Receipt { get; set; }
    }

    public class DeleteReceiptTransactionHistoriesCommandHandler : ApplicationCommandHandler<DeleteReceiptTransactionHistoriesCommand>
    {
        private readonly ITransactionHistoriesRepository transactionHistoriesRepository;

        public DeleteReceiptTransactionHistoriesCommandHandler(ITransactionHistoriesRepository transactionHistoriesRepository)
        {
            this.transactionHistoriesRepository = transactionHistoriesRepository;
        }
        public override async Task HandleAsync(DeleteReceiptTransactionHistoriesCommand command, CancellationToken cancellationToken = default)
        {
            var receipt = command.Receipt;
            await transactionHistoriesRepository.RemoveByDocumentAsync(DocumentType.Receipt, receipt.Id);
        }
    }
}
