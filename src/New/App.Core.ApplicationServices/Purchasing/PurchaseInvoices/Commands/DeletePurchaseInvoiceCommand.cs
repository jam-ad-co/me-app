using App.Core.Domain.Purchasing.PurchaseInvoices;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Purchasing.PurchaseInvoices.Commands
{
    public class DeletePurchaseInvoiceCommand : ICommand
    {
        public DeletePurchaseInvoiceCommand(long id)
        {
            Id = id;
        }

        public long Id { get; set; }
    }

    public class DeletePurchaseInvoiceCommandHandler : ApplicationCommandHandler<DeletePurchaseInvoiceCommand>
    {
        private readonly IPurchaseInvoicesRepository purchaseInvoicesRepository;

        public DeletePurchaseInvoiceCommandHandler(IPurchaseInvoicesRepository purchaseInvoicesRepository)
        {
            this.purchaseInvoicesRepository = purchaseInvoicesRepository;
        }

        public override async Task HandleAsync(DeletePurchaseInvoiceCommand command, CancellationToken cancellationToken = default)
        {
            var invoice = await purchaseInvoicesRepository.GetAsync(command.Id, cancellationToken);
            invoice.IfNull().Throw<NotFoundException>();

            invoice.Delete();

            await purchaseInvoicesRepository.RemoveAsync(invoice, cancellationToken);
        }
    }
}
