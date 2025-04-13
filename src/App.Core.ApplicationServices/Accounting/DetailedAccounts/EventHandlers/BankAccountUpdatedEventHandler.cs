//using App.Core.ApplicationServices.Accounting.DetailedAccounts.Command;
//using App.Core.Domain.Accounting.DetailedAccounts.Entites;
//using App.Core.Domain.BankAccounts.Entities;
//using App.Core.Domain.Events;
//using App.Framework.ApplicationServices;

//namespace App.Core.ApplicationServices.Accounting.DetailedAccounts.EventHandlers
//{
//    public class BankAccountUpdatedEventHandler : IEntityUpdatedHandler<BankAccount>
//    {
//        private readonly CommandPipeline commandPipeline;

//        public BankAccountUpdatedEventHandler(CommandPipeline commandPipeline)
//        {
//            this.commandPipeline = commandPipeline;
//        }

//        public async Task HandleAsync(EntityUpdated<BankAccount> domainEvent, CancellationToken cancellationToken = default)
//        {
//            var bankAccount = domainEvent.Entity;
//            var command = new UpdateDetailedAccountCommand(bankAccount.Id, bankAccount.Code, bankAccount.Title, DetailedAccountType.BankAccount, bankAccount.IsActive, bankAccount.Version);

//            await commandPipeline.SendAsync(command, cancellationToken);
//        }
//    }
//}
