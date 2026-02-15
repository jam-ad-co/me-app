using App.Core.Domain.Trade.SalesReturnInvoices;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Shared.ApplicationsServices;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Trade.SalesReturnInvoices.Commands
{
    public class DeleteSalesReturnInvoiceCommand : ICommand
    {
        public DeleteSalesReturnInvoiceCommand(long id, int? version)
        {
            Id = id;
            Version = version;
        }

        public long Id { get; set; }
        public int? Version { get; set; }
    }

    public class DeleteSalesReturnInvoiceCommandHandler : ApplicationCommandHandler<DeleteSalesReturnInvoiceCommand>
    {
        private readonly ISalesReturnInvoicesRepository salesReturnInvoicesRepository;

        public DeleteSalesReturnInvoiceCommandHandler(ISalesReturnInvoicesRepository salesReturnInvoicesRepository)
        {
            this.salesReturnInvoicesRepository = salesReturnInvoicesRepository;
        }

        public override async Task HandleAsync(DeleteSalesReturnInvoiceCommand command, CancellationToken cancellationToken = default)
        {
            var invoice = await salesReturnInvoicesRepository.FindByIdAsync(command.Id, cancellationToken);

            invoice.IfNull().Throw<NotFoundException>();

            invoice.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            invoice.Delete();

            await salesReturnInvoicesRepository.RemoveAsync(invoice, cancellationToken);
        }
    }
}
