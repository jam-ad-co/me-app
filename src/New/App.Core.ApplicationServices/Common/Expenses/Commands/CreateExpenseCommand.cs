using App.Core.Domain.Common.DetailAccounts;
using App.Core.Domain.Common.Expenses;
using App.Framework.ApplicationServices;
using App.Shared.ApplicationsServices;
using App.Shared.Extensions;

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
        private readonly IDetailAccountRepository detailAccountRepository;

        public CreateExpenseCommandHandler(IExpensesRepository expensesRepository,
            IDetailAccountRepository detailAccountRepository)
        {
            this.expensesRepository = expensesRepository;
            this.detailAccountRepository = detailAccountRepository;
        }

        public override async Task<int> HandleAsync(CreateExpenseCommand command, CancellationToken cancellationToken = default)
        {
            if(string.IsNullOrWhiteSpace(command.Code)) 
                command.Code = await expensesRepository.GenerateNextCodeAsync(0, cancellationToken);
            else
                await expensesRepository.EnsureCodeIsUniqueAsync(command.Code, cancellationToken);

            await expensesRepository.EnsureTitleIsUniqueAsync(command.Title, cancellationToken);

            var id = await detailAccountRepository.GenerateNextIdAsync(cancellationToken);
            var expense = new Expense(id, command.Code, command.Title, command.IsActive);

            await expensesRepository.AddAsync(expense, cancellationToken);

            return id;
        }
    }
}
