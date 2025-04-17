using App.Core.Domain.Accounting.Accounts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Accounting.Accounts.Command
{
    public class UpdateAccountCommand : ICommand
    {
        public UpdateAccountCommand(short id, string code, string title, bool checkNormalBalance, int version)
        {
            Id = id;
            Code = code;
            Title = title;
            CheckNormalBalance = checkNormalBalance;
            Version = version;
        }
        public short Id { get; }
        public string Code { get; }
        public string Title { get; }
        public bool CheckNormalBalance { get; }
        public int Version { get; }
    }

    public class UpdateAccountCommandHandler : CommandHandler<UpdateAccountCommand>
    {
        private readonly IAccountsRepository accountsRepository;

        public UpdateAccountCommandHandler(IAccountsRepository accountsRepository)
        {
            this.accountsRepository = accountsRepository;
        }

        public override async Task HandleAsync(UpdateAccountCommand command, CancellationToken cancellationToken = default)
        {
            var account = await accountsRepository.GetAsync(command.Id, cancellationToken);

            account.IfNull().Throw<NotFoundException>();

            account.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            if (account.Code != command.Code) 
            {
                var codeExists = await accountsRepository.CodeExistsAsync(command.Code, cancellationToken);
                codeExists.IfTrue().Throw(AccountExceptions.AccountCodeConflictException);
            }

            if (account.Title != command.Title) 
            {
                var titleExists = await accountsRepository.TitleExistsAsync(command.Title, cancellationToken);
                titleExists.IfTrue().Throw(AccountExceptions.AccountTitleConflictException);
            }

            account.Update(command.Code, command.Title, command.CheckNormalBalance);

            await accountsRepository.UpdateAsync(account, cancellationToken);
        }
    }
}