using App.Core.Domain.Trade.PurchaseReturnInvoices;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Trade.PurchaseReturnInvoices.Commands
{
    public class DeletePurchaseReturnInvoiceCommand : ICommand
    {
        public DeletePurchaseReturnInvoiceCommand(long id, int? version)
        {
            Id = id;
            Version = version;
        }

        public long Id { get; set; }
        public int? Version { get; set; }
    }

    public class DeletePurchaseReturnInvoiceCommandHandler : ApplicationCommandHandler<DeletePurchaseReturnInvoiceCommand>
    {
        private readonly IPurchaseReturnInvoicesRepository purchaseReturnInvoicesRepository;

        public DeletePurchaseReturnInvoiceCommandHandler(IPurchaseReturnInvoicesRepository PurchaseReturnInvoicesRepository)
        {
            this.purchaseReturnInvoicesRepository = PurchaseReturnInvoicesRepository;
        }

        public override async Task HandleAsync(DeletePurchaseReturnInvoiceCommand command, CancellationToken cancellationToken = default)
        {
            var invoice = await purchaseReturnInvoicesRepository.FindByIdAsync(command.Id, cancellationToken);

            invoice.IfNull().Throw<NotFoundException>();

            invoice.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            invoice.Delete();

            await purchaseReturnInvoicesRepository.RemoveAsync(invoice, cancellationToken);
        }
    }
}
