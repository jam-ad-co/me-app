using App.Core.Domain.Trade.PurchaseInvoices;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Trade.PurchaseInvoices.Commands
{
    public class DeletePurchaseInvoiceCommand : ICommand
    {
        public DeletePurchaseInvoiceCommand(long id, int? version)
        {
            Id = id;
            Version = version;
        }

        public long Id { get; set; }
        public int? Version { get; set; }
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
            var invoice = await purchaseInvoicesRepository.FindByIdAsync(command.Id, cancellationToken);
            
            invoice.IfNull().Throw<NotFoundException>();

            invoice.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            invoice.Delete();

            await purchaseInvoicesRepository.RemoveAsync(invoice, cancellationToken);
        }
    }
}
