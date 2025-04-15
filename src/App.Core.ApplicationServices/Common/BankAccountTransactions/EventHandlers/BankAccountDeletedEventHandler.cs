//using App.Core.ApplicationServices.Common.BankAccountTransactions.Commands;
//using App.Core.Domain.Common.BankAccounts;
//using App.Core.Domain.Common.BankAccountTransactions;
//using App.Core.Domain.Events;
//using App.Framework.ApplicationServices;
//using App.Framework.Exceptions;
//using App.Framework.Validation.Throw;

//namespace App.Core.ApplicationServices.Common.BankAccountTransactions.EventHandlers
//{
//    public class BankAccountDeletedEventHandler : IEntityDeletedHandler<BankAccount>
//    {
//        private readonly CommandPipeline commandPipeline;
//        private readonly IBankAccountTransactionRepository bankAccountTransactionRepository;

//        public BankAccountDeletedEventHandler(CommandPipeline commandPipeline,
//            IBankAccountTransactionRepository bankAccountTransactionRepository)
//        {
//            this.commandPipeline = commandPipeline;
//            this.bankAccountTransactionRepository = bankAccountTransactionRepository;
//        }

//        public async Task HandleAsync(EntityDeleted<BankAccount> domainEvent, CancellationToken cancellationToken = default)
//        {
//            var bankAccount = domainEvent.Entity;

//            // در صورتی که یک حساب بانکی پاک شود اطلاعات تراکنش ها نیز پاک میشود
//            // مشخصا همیشه تراکنش اول دوره نال خواهد بود
//            var bankAccountTransaction = await bankAccountTransactionRepository.GetByReferenceAsync(BankAccountTransactionType.Opening, bankAccount.Id, cancellationToken);
//            if (bankAccountTransaction == null)
//                return;

//            var command = new DeleteBankAccountTransactionCommand(bankAccountTransaction.Id);

//            await commandPipeline.SendAsync(command, cancellationToken);
//        }
//    }
//}
