using App.Core.ApplicationsServices;
using App.Core.Domain.Common.TransactionHistories;
using App.Core.Domain.Treasury.Receipts;
using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Common.TransactionHistories.Commands
{
    public class AddOrUpdateReceiptTransactionHistoriesCommand : ICommand
    {
        public AddOrUpdateReceiptTransactionHistoriesCommand(Receipt receipt)
        {
            Receipt = receipt;
        }

        public Receipt Receipt { get; set; }
    }

    public class AddOrUpdateReceiptTransactionHistoriesCommandHandler : ApplicationCommandHandler<AddOrUpdateReceiptTransactionHistoriesCommand>
    {
        private readonly ITransactionHistoriesRepository transactionHistoriesRepository;

        public AddOrUpdateReceiptTransactionHistoriesCommandHandler(ITransactionHistoriesRepository transactionHistoriesRepository)
        {
            this.transactionHistoriesRepository = transactionHistoriesRepository;
        }

        public override async Task HandleAsync(AddOrUpdateReceiptTransactionHistoriesCommand command, CancellationToken cancellationToken = default)
        {
            var receipt = command.Receipt;
            await transactionHistoriesRepository.RemoveByDocumentAsync(DocumentType.Receipt, receipt.Id);

            foreach (var item in receipt.Cashes)
            {
                var id = await transactionHistoriesRepository.GenerateNextIdAsync(cancellationToken);

                var history = new TransactionHistory(id, item.CashBoxId, DocumentType.Receipt, receipt.Id, receipt.Number,
                    item.Description, receipt.Date, item.Amount, 0, receipt.FinancialPeriodId);

                await transactionHistoriesRepository.AddAsync(history, cancellationToken);
            }

            foreach (var item in receipt.Banks)
            {
                var id = await transactionHistoriesRepository.GenerateNextIdAsync(cancellationToken);

                var history = new TransactionHistory(id, item.BankAccountId, DocumentType.Receipt, receipt.Id, receipt.Number,
                    item.Description, receipt.Date, item.Amount, 0, receipt.FinancialPeriodId);

                await transactionHistoriesRepository.AddAsync(history, cancellationToken);
            }

            foreach (var item in receipt.Poses)
            {
                var id = await transactionHistoriesRepository.GenerateNextIdAsync(cancellationToken);

                var history = new TransactionHistory(id, item.PosId, DocumentType.Receipt, receipt.Id, receipt.Number,
                    item.Description, receipt.Date, item.Amount, 0, receipt.FinancialPeriodId);

                await transactionHistoriesRepository.AddAsync(history, cancellationToken);
            }

            foreach (var item in receipt.Cheques)
            {
                var id = await transactionHistoriesRepository.GenerateNextIdAsync(cancellationToken);

                var history = new TransactionHistory(id, item.CashBoxId, DocumentType.Receipt, receipt.Id, receipt.Number,
                    item.Description, receipt.Date, item.Amount, 0, receipt.FinancialPeriodId);

                await transactionHistoriesRepository.AddAsync(history, cancellationToken);
            }

            var creditId = await transactionHistoriesRepository.GenerateNextIdAsync(cancellationToken);

            var creditHistory = new TransactionHistory(creditId, receipt.DetailedAccountId, DocumentType.Receipt, receipt.Id, receipt.Number,
                receipt.Description, receipt.Date, 0, receipt.TotalAmount, receipt.FinancialPeriodId);

            await transactionHistoriesRepository.AddAsync(creditHistory, cancellationToken);


        }
    }
}
