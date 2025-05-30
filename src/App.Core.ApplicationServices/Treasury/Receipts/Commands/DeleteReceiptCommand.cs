using App.Core.ApplicationsServices;
using App.Core.Domain.Exceptions;
using App.Core.Domain.Treasury.Receipts;
using App.Core.Domain.Treasury.ReceivableCheques;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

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
        private readonly IReceivableChequesRepository receivableChequesRepository;

        public DeleteReceiptCommandHandler(IReceiptsRepository receiptsRepository,
            IReceivableChequesRepository receivableChequesRepository)
        {
            this.receiptsRepository = receiptsRepository;
            this.receivableChequesRepository = receivableChequesRepository;
        }

        public override async Task HandleAsync(DeleteReceiptCommand command, CancellationToken cancellationToken = default)
        {
            var receipt = await receiptsRepository.GetAsync(command.Id, cancellationToken);

            receipt.IfNull().Throw<NotFoundException>();

            await RemoveChequesAsync(receipt, cancellationToken);

            receipt.Delete();

            await receiptsRepository.RemoveAsync(receipt, cancellationToken);
        }

        private async Task RemoveChequesAsync(Receipt receipt, CancellationToken cancellationToken)
        {
            foreach (var item in receipt.Cheques)
            {
                var receivableCheque = await receivableChequesRepository.GetAsync(item.ReceivableChequeId);

                receivableCheque.CanManipulate().IfFalse()
                    .Throw(BusinessException.Create($"چک شماره {item.Number} در وضعیتی نیست که بتوانید آنرا حذف کنید."));

                receivableCheque.Delete();
                await receivableChequesRepository.RemoveAsync(receivableCheque, cancellationToken);
            }
        }
    }
}
