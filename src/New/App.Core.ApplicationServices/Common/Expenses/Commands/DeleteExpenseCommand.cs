using App.Core.Domain.Common.Expenses;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;
using App.Shared.Extensions;

namespace App.Core.ApplicationServices.Common.Expenses.Commands
{
    public class DeleteExpenseCommand : ICommand
    {
        public DeleteExpenseCommand(int id, int? version)
        {
            Id = id;
            Version = version;
        }

        public int Id { get; set; }
        public int? Version { get; set; }
    }

    public class DeleteExpenseCommandHandler : ApplicationCommandHandler<DeleteExpenseCommand>
    {
        private readonly IExpensesRepository expensesRepository;

        public DeleteExpenseCommandHandler(IExpensesRepository expensesRepository)
        {
            this.expensesRepository = expensesRepository;
        }

        public override async Task HandleAsync(DeleteExpenseCommand command, CancellationToken cancellationToken = default)
        {
            var expense = await expensesRepository.FindOrThrowAsync(command.Id, cancellationToken);

            expense.EnsureVersionUnchanged(command.Version);

            expense.Delete();

            await expensesRepository.RemoveAsync(expense, cancellationToken);
        }
    }
}
