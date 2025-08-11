using App.Core.Domain.Sales.SalesInvoices;
using App.Core.Domain.Treasury.Receipts;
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

        public DeleteReceiptCommandHandler(IReceiptsRepository receiptsRepository)
        {
            this.receiptsRepository = receiptsRepository;
        }

        public async override Task HandleAsync(DeleteReceiptCommand command, CancellationToken cancellationToken = default)
        {
            var receipt = await receiptsRepository.GetAsync(command.Id, cancellationToken);
            receipt.IfNull().Throw<NotFoundException>();

            receipt.Delete();

            await receiptsRepository.RemoveAsync(receipt, cancellationToken);
        }
    }
}
