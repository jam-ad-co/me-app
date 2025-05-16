using App.Core.ApplicationServices.Common.CreateCashBoxTransactionHistories.Commands;
using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Common.CashBoxTransactionHistories;
using App.Core.Domain.Events;
using App.Core.Domain.Treasury.Receipts;
using App.Framework.ApplicationServices;

namespace App.Presentation.Api.Consumers.Treasury.Receipts
{
    public class CreatedEventHandler : IEntityCreatedHandler<Receipt>
    {
        private readonly CommandPipeline commandPipeline;
        private readonly IDetailedAccountsRepository detailedAccountsRepository;

        public CreatedEventHandler(CommandPipeline commandPipeline,
            IDetailedAccountsRepository detailedAccountsRepository)
        {
            this.commandPipeline = commandPipeline;
            this.detailedAccountsRepository = detailedAccountsRepository;
        }

        public async Task HandleAsync(EntityCreated<Receipt> domainEvent, CancellationToken cancellationToken = default)
        {
            var receipt = domainEvent.Entity;

            foreach (var item in receipt.Cashes)
            {
                var createCashBoxTransaction = new CreateCashBoxTransactionHistoryCommand(item.PredefinedAccountMappingId, receipt.TransactionDate,
                    item.Description, 0, item.Amount, CashBoxTransactionType.Receipt, item.Id, receipt.FinancialPeriodId);

                await commandPipeline.SendAsync(createCashBoxTransaction, cancellationToken);
            }
        }
    }
}