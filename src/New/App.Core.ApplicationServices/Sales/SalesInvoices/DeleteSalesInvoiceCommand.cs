using App.Core.Domain.Sales.Invoices;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Sales.Invoices
{
    public class DeleteSalesInvoiceCommand : ICommand
    {
        public DeleteSalesInvoiceCommand(long id)
        {
            Id = id;
        }

        public long Id { get; set; }
    }

    public class DeleteSalesInvoiceCommandHandler : ApplicationCommandHandler<DeleteSalesInvoiceCommand>
    {
        private readonly ISalesInvoicesRepository invoicesRepository;

        public DeleteSalesInvoiceCommandHandler(ISalesInvoicesRepository invoicesRepository)
        {
            this.invoicesRepository = invoicesRepository;
        }

        public override async Task HandleAsync(DeleteSalesInvoiceCommand command, CancellationToken cancellationToken = default)
        {
            var invoice = await invoicesRepository.GetAsync(command.Id, cancellationToken);
            invoice.IfNull().Throw<NotFoundException>();

            invoice.Delete();

            await invoicesRepository.RemoveAsync(invoice, cancellationToken);
        }
    }
}
