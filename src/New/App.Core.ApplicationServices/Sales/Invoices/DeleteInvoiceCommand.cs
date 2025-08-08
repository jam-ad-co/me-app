using App.Core.Domain.Sales.Invoices;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Sales.Invoices
{
    public class DeleteInvoiceCommand : ICommand
    {
        public DeleteInvoiceCommand(long id)
        {
            Id = id;
        }

        public long Id { get; set; }
    }

    public class DeleteInvoiceCommandHandler : ApplicationCommandHandler<DeleteInvoiceCommand>
    {
        private readonly IInvoicesRepository invoicesRepository;

        public DeleteInvoiceCommandHandler(IInvoicesRepository invoicesRepository)
        {
            this.invoicesRepository = invoicesRepository;
        }

        public override async Task HandleAsync(DeleteInvoiceCommand command, CancellationToken cancellationToken = default)
        {
            var invoice = await invoicesRepository.GetAsync(command.Id, cancellationToken);
            invoice.IfNull().Throw<NotFoundException>();

            invoice.Delete();

            await invoicesRepository.RemoveAsync(invoice, cancellationToken);
        }
    }
}
