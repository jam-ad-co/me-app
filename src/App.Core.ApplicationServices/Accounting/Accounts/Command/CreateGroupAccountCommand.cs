using App.Core.Domain.Accounting.Accounts;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Accounting.Accounts.Command
{
    public class CreateGroupAccountCommand : ICommand<short>
    {
        public CreateGroupAccountCommand(string code, string title, AccountType type, bool checkNormalBalance)
        {
            Code = code;
            Title = title;
            Type = type;
            CheckNormalBalance = checkNormalBalance;
        }

        public string Code { get; }
        public string Title { get; }
        public AccountType Type { get; }
        public bool CheckNormalBalance { get; }
    }

    public class CreateGroupAccountCommandHandler : CommandHandler<CreateGroupAccountCommand, short>
    {
        private readonly IAccountsRepository accountsRepository;

        public CreateGroupAccountCommandHandler(IAccountsRepository accountsRepository)
        {
            this.accountsRepository = accountsRepository;
        }

        public override async Task<short> HandleAsync(CreateGroupAccountCommand command, CancellationToken cancellationToken = default)
        {
            var codeExists = await accountsRepository.CodeExistsAsync(command.Code, cancellationToken);
            codeExists.IfTrue().Throw(AccountExceptions.AccountCodeConflictException);

            var titleExists = await accountsRepository.TitleExistsAsync(command.Title, cancellationToken);
            titleExists.IfTrue().Throw(AccountExceptions.AccountTitleConflictException);

            var id = await accountsRepository.GenerateNextIdAsync(cancellationToken);

            var account = new Account(id, command.Code, command.Title, command.Type, command.CheckNormalBalance);

            await accountsRepository.AddAsync(account, cancellationToken);

            return id;
        }
    }
}
