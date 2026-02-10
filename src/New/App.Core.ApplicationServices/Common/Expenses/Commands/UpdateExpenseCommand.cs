using App.Core.Domain.Common.Expenses;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.Expenses.Commands
{
    public class UpdateExpenseCommand : ICommand
    {
        public UpdateExpenseCommand(int id, string code, string title, bool isActive, int? version)
        {
            Id = id;
            Code = code;
            Title = title;
            IsActive = isActive;
            Version = version;
        }

        public int Id { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }
        public int? Version { get; set; }
    }

    public class UpdateExpenseCommandHandler : ApplicationCommandHandler<UpdateExpenseCommand>
    {
        private readonly IExpensesRepository expensesRepository;

        public UpdateExpenseCommandHandler(IExpensesRepository expensesRepository)
        {
            this.expensesRepository = expensesRepository;
        }

        public override async Task HandleAsync(UpdateExpenseCommand command, CancellationToken cancellationToken = default)
        {
            var expense = await expensesRepository.GetByIdAsync(command.Id, cancellationToken);

            expense.IfNull().Throw<NotFoundException>();

            expense.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            if (string.IsNullOrWhiteSpace(command.Code))
                command.Code = expense.Code;

            if (command.Code != expense.Code)
            {
                var codeExists = await expensesRepository.CodeExistsAsync(command.Code, cancellationToken);
                codeExists.IfTrue().Throw(ExpenseExceptions.CodeConflictException());
            }

            if (command.Title != expense.Title)
            {
                var titleExists = await expensesRepository.TitleExistsAsync(command.Title, cancellationToken);
                titleExists.IfTrue().Throw(ExpenseExceptions.TitleConflictException());
            }

            expense.Update(command.Code, command.Title, command.IsActive);

            await expensesRepository.UpdateAsync(expense, cancellationToken);
        }
    }
}
