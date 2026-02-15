using App.Core.Domain.Treasury.Receipts;
using App.Core.Domain.Treasury.ReceivableChecks;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Treasury.Receipts.Commands
{
    public class DeleteReceiptCommand : ICommand
    {
        public DeleteReceiptCommand(long id, int? version)
        {
            Id = id;
            Version = version;
        }

        public long Id { get; set; }
        public int? Version { get; set; }
    }

    public class DeleteReceiptCommandHandler : ApplicationCommandHandler<DeleteReceiptCommand>
    {
        private readonly IReceiptsRepository receiptsRepository;
        private readonly IReceivableChecksRepository receivableCheckRepository;

        public DeleteReceiptCommandHandler(IReceiptsRepository receiptsRepository,
            IReceivableChecksRepository receivableCheckRepository)
        {
            this.receiptsRepository = receiptsRepository;
            this.receivableCheckRepository = receivableCheckRepository;
        }

        public async override Task HandleAsync(DeleteReceiptCommand command, CancellationToken cancellationToken = default)
        {
            var receipt = await receiptsRepository.FindByIdAsync(command.Id, cancellationToken);
            
            receipt.IfNull().Throw<NotFoundException>();

            receipt.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            if (receipt.Checks.Any())
            {
                var receivableChecks = await receivableCheckRepository.FindByIdsAsync(receipt.Checks.Select(x => x.ReceivableCheckId));

                foreach (var item in receivableChecks)
                    item.Delete();

                receipt.Delete();

                await receiptsRepository.RemoveAsync(receipt, cancellationToken);
                await receivableCheckRepository.RemoveAsync(receivableChecks);
            }
            else 
            {
                receipt.Delete();

                await receiptsRepository.RemoveAsync(receipt, cancellationToken);
            }
        }
    }
}
