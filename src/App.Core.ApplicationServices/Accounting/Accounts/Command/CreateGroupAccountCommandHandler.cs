using App.Core.Domain.Accounting.Accounts;
using App.Core.Domain.Accounting.Accounts.Contracts;
using App.Core.Domain.Accounting.Accounts.Entities;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Accounting.Accounts.Command
{
    public class CreateGroupAccountCommandHandler : CommandHandler<CreateGroupAccountCommand, long>
    {
        private readonly IAccountsRepository accountsRepository;

        public CreateGroupAccountCommandHandler(IAccountsRepository accountsRepository)
        {
            this.accountsRepository = accountsRepository;
        }

        public override async Task<long> HandleAsync(CreateGroupAccountCommand command, CancellationToken cancellationToken = default)
        {
            var codeExists = await accountsRepository.CodeExistsAsync(command.Code, cancellationToken);
            codeExists.IfTrue().Throw(Exceptions.AccountCodeConflictException);

            var titleExists = await accountsRepository.TitleExistsAsync(command.Title, cancellationToken);
            titleExists.IfTrue().Throw(Exceptions.AccountTitleConflictException);

            var id = await accountsRepository.GenerateNextIdAsync(cancellationToken);

            var account = new Account(id, command.Code, command.Title, command.Type, command.CheckNormalBalance);

            await accountsRepository.AddAsync(account, cancellationToken);

            return id;
        }
    }
}