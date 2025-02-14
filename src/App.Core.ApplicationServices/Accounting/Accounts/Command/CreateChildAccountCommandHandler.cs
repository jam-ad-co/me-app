using App.Core.Domain.Accounting.Accounts;
using App.Core.Domain.Accounting.Accounts.Contracts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Accounting.Accounts.Command
{
    public class CreateChildAccountCommandHandler : CommandHandler<CreateChildAccountCommand, long>
    {
        private readonly IAccountsRepository accountsRepository;

        public CreateChildAccountCommandHandler(IAccountsRepository accountsRepository)
        {
            this.accountsRepository = accountsRepository;
        }

        public override async Task<long> HandleAsync(CreateChildAccountCommand command, CancellationToken cancellationToken = default)
        {
            var parentAccount = await accountsRepository.GetAsync(command.ParentId, cancellationToken);
            parentAccount.IfNull().Throw<NotFoundException>();

            var codeExists = await accountsRepository.CodeExistsAsync(command.Code, cancellationToken);
            codeExists.IfTrue().Throw(Exceptions.AccountCodeConflictException);

            var titleExists = await accountsRepository.TitleExistsAsync(command.Title, cancellationToken);
            titleExists.IfTrue().Throw(Exceptions.AccountTitleConflictException);

            var childId = await accountsRepository.GenerateNextIdAsync(cancellationToken);
            var childAccount = parentAccount.AddChild(childId, command.Code, command.Title, command.CheckNormalBalance);

            return childId;
        }
    }
}
