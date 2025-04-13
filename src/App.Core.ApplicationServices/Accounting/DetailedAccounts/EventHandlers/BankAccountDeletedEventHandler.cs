//using App.Core.ApplicationServices.Accounting.DetailedAccounts.Command;
//using App.Core.Domain.Accounting.DetailedAccounts.Contracts;
//using App.Core.Domain.BankAccounts.Entities;
//using App.Core.Domain.Events;
//using App.Framework.ApplicationServices;

//namespace App.Core.ApplicationServices.Accounting.DetailedAccounts.EventHandlers
//{
//    public class BankAccountDeletedEventHandler : IEntityDeletedHandler<BankAccount>
//    {
//        private readonly CommandPipeline commandPipeline;
//        private readonly IDetailedAccountsRepository detailedAccountsRepository;

//        public BankAccountDeletedEventHandler(CommandPipeline commandPipeline,
//            IDetailedAccountsRepository detailedAccountsRepository)
//        {
//            this.commandPipeline = commandPipeline;
//            this.detailedAccountsRepository = detailedAccountsRepository;
//        }

//        public async Task HandleAsync(EntityDeleted<BankAccount> domainEvent, CancellationToken cancellationToken = default)
//        {
//            var bankAccount = domainEvent.Entity;

//            var command = new DeleteDetailedAccountCommand(bankAccount.Id);

//            await commandPipeline.SendAsync(command, cancellationToken);
//        }
//    }
//}
