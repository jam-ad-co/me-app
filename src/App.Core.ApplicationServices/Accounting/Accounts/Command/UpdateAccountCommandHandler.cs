using App.Core.Domain.Accounting.Accounts;
using App.Core.Domain.Accounting.Accounts.Contracts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Accounting.Accounts.Command
{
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

            var codeExists = await accountsRepository.CodeExistsAsync(command.Code, cancellationToken);
            (codeExists && account.Code != command.Code).IfTrue().Throw(Exceptions.AccountCodeConflictException);

            var titleExists = await accountsRepository.TitleExistsAsync(command.Title, cancellationToken);
            (titleExists && account.Title != command.Title).IfTrue().Throw(Exceptions.AccountTitleConflictException);

            account.Update(command.Code, command.Title, command.CheckNormalBalance);

            await accountsRepository.UpdateAsync(account, cancellationToken);
        }
    }

}