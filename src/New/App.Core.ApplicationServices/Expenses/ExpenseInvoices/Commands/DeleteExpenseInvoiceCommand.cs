using App.Core.Domain.Expenses.ExpenseInvoices;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Expenses.ExpenseInvoices.Commands
{
    public class DeleteExpenseInvoiceCommand : ICommand
    {
        public DeleteExpenseInvoiceCommand(long id, int? version)
        {
            Id = id;
            Version = version;
        }

        public long Id { get; set; }
        public int? Version { get; set; }
    }

    public class DeleteExpenseInvoiceCommandHandler : ApplicationCommandHandler<DeleteExpenseInvoiceCommand>
    {
        private readonly IExpenseInvoicesRepository expenseInvoicesRepository;

        public DeleteExpenseInvoiceCommandHandler(IExpenseInvoicesRepository expenseInvoicesRepository)
        {
            this.expenseInvoicesRepository = expenseInvoicesRepository;
        }

        public override async Task HandleAsync(DeleteExpenseInvoiceCommand command, CancellationToken cancellationToken = default)
        {
            var invoice = await expenseInvoicesRepository.FindByIdAsync(command.Id, cancellationToken);

            invoice.IfNull().Throw<NotFoundException>();

            invoice.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();
            invoice.Delete();

            await expenseInvoicesRepository.RemoveAsync(invoice, cancellationToken);
        }
    }
}
