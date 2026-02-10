using App.Core.Domain.Common.Nodes;
using App.Core.Domain.Treasury.ReceivableCheckBankings;
using App.Core.Domain.Treasury.ReceivableChecks;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Treasury.ReceivableCheckTransactions.Commands
{
    public class DeleteReceivableCheckTransactionCommand : ICommand 
    {
        public DeleteReceivableCheckTransactionCommand(long id, int? version)
        {
            Id = id;
            Version = version;
        }

        public long Id { get; set; }
        public int? Version { get; set; }
    }

    public class DeleteReceivableCheckTransactionCommandHandler : ApplicationCommandHandler<DeleteReceivableCheckTransactionCommand>
    {
        private readonly IReceivableCheckTransactionsRepository receivableCheckTransactionsRepository;
        private readonly IReceivableChecksRepository receivableCheckRepository;
        private readonly INodesRepository nodesRepository;

        public DeleteReceivableCheckTransactionCommandHandler(IReceivableCheckTransactionsRepository receivableCheckTransactionsRepository,
            IReceivableChecksRepository receivableCheckRepository,
            INodesRepository nodesRepository)
        {
            this.receivableCheckTransactionsRepository = receivableCheckTransactionsRepository;
            this.receivableCheckRepository = receivableCheckRepository;
            this.nodesRepository = nodesRepository;
        }

        public override async Task HandleAsync(DeleteReceivableCheckTransactionCommand command, CancellationToken cancellationToken = default)
        {
            var receivableCheckTransaction = await receivableCheckTransactionsRepository.GetByIdAsync(command.Id, cancellationToken);
            
            receivableCheckTransaction.IfNull().Throw<NotFoundException>();

            receivableCheckTransaction.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            var receivableCheck = await receivableCheckRepository.GetByIdAsync(receivableCheckTransaction.ReceivableCheckId, cancellationToken);

            receivableCheck.RemoveTransaction(receivableCheckTransaction.Id);

            receivableCheckTransaction.Delete();
            
            await receivableCheckRepository.UpdateAsync(receivableCheck, cancellationToken);
            await receivableCheckTransactionsRepository.RemoveAsync(receivableCheckTransaction, cancellationToken);
        }
    }
}
