using App.Core.Domain.Treasury.Receipts;
using App.Core.Domain.Treasury.ReceivableCheques;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Treasury.Receipts.Commands
{
    public class DeleteReceiptCommand : ICommand
    {
        public DeleteReceiptCommand(long id)
        {
            Id = id;
        }

        public long Id { get; set; }
    }

    public class DeleteReceiptCommandHandler : ApplicationCommandHandler<DeleteReceiptCommand>
    {
        private readonly IReceiptsRepository receiptsRepository;
        private readonly IReceivableChequeRepository receivableChequeRepository;

        public DeleteReceiptCommandHandler(IReceiptsRepository receiptsRepository,
            IReceivableChequeRepository receivableChequeRepository)
        {
            this.receiptsRepository = receiptsRepository;
            this.receivableChequeRepository = receivableChequeRepository;
        }

        public async override Task HandleAsync(DeleteReceiptCommand command, CancellationToken cancellationToken = default)
        {
            var receipt = await receiptsRepository.GetAsync(command.Id, cancellationToken);
            receipt.IfNull().Throw<NotFoundException>();

            if (receipt.Cheques.Any())
            {
                var receivableCheques = await receivableChequeRepository.GetAsync(receipt.Cheques.Select(x => x.ReceivableChequeId));

                foreach (var item in receivableCheques)
                    item.Delete();

                receipt.Delete();

                await receiptsRepository.RemoveAsync(receipt, cancellationToken);
                await receivableChequeRepository.RemoveAsync(receivableCheques);
            }
            else 
            {
                receipt.Delete();

                await receiptsRepository.RemoveAsync(receipt, cancellationToken);
            }
        }
    }
}
