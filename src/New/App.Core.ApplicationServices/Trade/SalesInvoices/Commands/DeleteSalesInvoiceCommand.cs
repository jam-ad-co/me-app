using App.Core.Domain.Trade.SalesInvoices;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Trade.SalesInvoices.Commands
{
    public class DeleteSalesInvoiceCommand : ICommand
    {
        public DeleteSalesInvoiceCommand(long id, int? version)
        {
            Id = id;
            Version = version;
        }

        public long Id { get; set; }
        public int? Version { get; set; }
    }

    public class DeleteSalesInvoiceCommandHandler : ApplicationCommandHandler<DeleteSalesInvoiceCommand>
    {
        private readonly ISalesInvoicesRepository salesInvoicesRepository;

        public DeleteSalesInvoiceCommandHandler(ISalesInvoicesRepository salesInvoicesRepository)
        {
            this.salesInvoicesRepository = salesInvoicesRepository;
        }

        public override async Task HandleAsync(DeleteSalesInvoiceCommand command, CancellationToken cancellationToken = default)
        {
            var invoice = await salesInvoicesRepository.FindByIdAsync(command.Id, cancellationToken);
            
            invoice.IfNull().Throw<NotFoundException>();

            invoice.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            invoice.Delete();

            await salesInvoicesRepository.RemoveAsync(invoice, cancellationToken);
        }
    }
}
