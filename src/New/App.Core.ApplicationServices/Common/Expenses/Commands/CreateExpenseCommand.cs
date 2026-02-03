using App.Core.Domain.Common.Expenses;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.Expenses.Commands
{
    public class CreateExpenseCommand : ICommand<int>
    {
        public CreateExpenseCommand(string code, string title, bool isActive)
        {
            Code = code;
            Title = title;
            IsActive = isActive;
        }

        public string Code { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateExpenseCommandHandler : ApplicationCommandHandler<CreateExpenseCommand, int>
    {
        private readonly IExpensesRepository expensesRepository;

        public CreateExpenseCommandHandler(IExpensesRepository expensesRepository)
        {
            this.expensesRepository = expensesRepository;
        }

        public override async Task<int> HandleAsync(CreateExpenseCommand command, CancellationToken cancellationToken = default)
        {
            var codeExists = await expensesRepository.CodeExistsAsync(command.Code, cancellationToken);
            codeExists.IfTrue().Throw(ExpenseExceptions.CodeConflictException());

            var titleExists = await expensesRepository.TitleExistsAsync(command.Title, cancellationToken);
            titleExists.IfTrue().Throw(ExpenseExceptions.TitleConflictException());

            if (string.IsNullOrWhiteSpace(command.Code))
                command.Code = await expensesRepository.GenerateNextCodeAsync(0, cancellationToken);

            var id = await expensesRepository.GenerateNextIdAsync(cancellationToken);

            var expense = new Expense(id, command.Code, command.Title, command.IsActive);

            await expensesRepository.AddAsync(expense, cancellationToken);

            return id;
        }
    }
}
