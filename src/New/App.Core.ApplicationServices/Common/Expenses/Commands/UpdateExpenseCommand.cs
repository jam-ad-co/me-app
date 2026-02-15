using App.Core.Domain.Common.Expenses;
using App.Framework.ApplicationServices;
using App.Shared.ApplicationsServices;
using App.Shared.Extensions;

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
            var expense = await expensesRepository.FindOrThrowAsync(command.Id, cancellationToken);

            expense.EnsureVersionUnchanged(command.Version);

            if (string.IsNullOrWhiteSpace(command.Code))
                command.Code = expense.Code;
            else if(expense.CodeChanged(command.Code))
                await expensesRepository.EnsureCodeIsUniqueAsync(command.Code, cancellationToken);

            if(expense.TitleChanged(command.Title))
                await expensesRepository.EnsureTitleIsUniqueAsync(command.Title, cancellationToken);

            expense.Update(command.Code, command.Title, command.IsActive);
        }
    }
}
