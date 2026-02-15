using App.Core.Domain.Trade.SalesProformaInvoices;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Trade.SalesProformaInvoices.Commands
{
    public class DeleteSalesProformaInvoiceCommand : ICommand
    {
        public DeleteSalesProformaInvoiceCommand(long id, int? version)
        {
            Id = id;
            Version = version;
        }

        public long Id { get; set; }
        public int? Version { get; set; }
    }

    public class DeleteSalesProformaInvoiceCommandHandler : ApplicationCommandHandler<DeleteSalesProformaInvoiceCommand>
    {
        private readonly ISalesProformaInvoicesRepository salesProformaInvoicesRepository;

        public DeleteSalesProformaInvoiceCommandHandler(ISalesProformaInvoicesRepository salesProformaInvoicesRepository)
        {
            this.salesProformaInvoicesRepository = salesProformaInvoicesRepository;
        }

        public override async Task HandleAsync(DeleteSalesProformaInvoiceCommand command, CancellationToken cancellationToken = default)
        {
            var invoice = await salesProformaInvoicesRepository.FindByIdAsync(command.Id, cancellationToken);

            invoice.IfNull().Throw<NotFoundException>();

            invoice.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            invoice.Delete();

            await salesProformaInvoicesRepository.RemoveAsync(invoice, cancellationToken);
        }
    }
}
