using App.Core.Domain.Accounting.Accounts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Accounting.Accounts.Command
{
    public class CreateChildAccountCommand : ICommand<short>
    {
        public CreateChildAccountCommand(short parentId, string code, string title, bool checkNormalBalance)
        {
            ParentId = parentId;
            Code = code;
            Title = title;
            CheckNormalBalance = checkNormalBalance;
        }

        public short ParentId { get; }
        public string Code { get; }
        public string Title { get; }
        public bool CheckNormalBalance { get; }
    }

    public class CreateChildAccountCommandHandler : CommandHandler<CreateChildAccountCommand, short>
    {
        private readonly IAccountsRepository accountsRepository;

        public CreateChildAccountCommandHandler(IAccountsRepository accountsRepository)
        {
            this.accountsRepository = accountsRepository;
        }

        public override async Task<short> HandleAsync(CreateChildAccountCommand command, CancellationToken cancellationToken = default)
        {
            var parentAccount = await accountsRepository.GetAsync(command.ParentId, cancellationToken);
            parentAccount.IfNull().Throw<NotFoundException>();

            var codeExists = await accountsRepository.CodeExistsAsync(command.Code, cancellationToken);
            codeExists.IfTrue().Throw(AccountExceptions.AccountCodeConflictException);

            var titleExists = await accountsRepository.TitleExistsAsync(command.Title, cancellationToken);
            titleExists.IfTrue().Throw(AccountExceptions.AccountTitleConflictException);

            var childId = await accountsRepository.GenerateNextIdAsync(cancellationToken);
            var childAccount = parentAccount.AddChild(childId, command.Code, command.Title, command.CheckNormalBalance);

            return childId;
        }
    }
}
