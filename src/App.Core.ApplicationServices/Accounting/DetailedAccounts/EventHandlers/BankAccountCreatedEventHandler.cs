//using App.Core.ApplicationServices.Accounting.DetailedAccounts.Command;
//using App.Core.Domain.Accounting.DetailedAccounts.Entites;
//using App.Core.Domain.BankAccounts.Entities;
//using App.Core.Domain.Events;
//using App.Framework.ApplicationServices;

//namespace App.Core.ApplicationServices.Accounting.DetailedAccounts.EventHandlers
//{
//    public class BankAccountCreatedEventHandler : IEntityCreatedHandler<BankAccount>
//    {
//        private readonly CommandPipeline commandPipeline;

//        public BankAccountCreatedEventHandler(CommandPipeline commandPipeline)
//        {
//            this.commandPipeline = commandPipeline;
//        }

//        public async Task HandleAsync(EntityCreated<BankAccount> domainEvent, CancellationToken cancellationToken = default)
//        {
//            var bankAccount = domainEvent.Entity;
//            var command = new CreatedDetailedAccountCommand(bankAccount.Id, bankAccount.Code, bankAccount.Title, DetailedAccountType.BankAccount, bankAccount.IsActive);

//            await commandPipeline.SendAsync(command, cancellationToken);
//        }
//    }
//}
