using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Accounting.DetailedAccounts.Contracts;
using App.Core.Domain.Accounting.DetailedAccounts.Entites;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Accounting.DetailedAccounts.Command
{
    public class CreateDetaileAccountCommandHandler : CommandHandler<CreatedDetailedAccountCommand, string> 
    {
        private readonly IDetailedAccountsRepository detailedAccountsRepository;

        public CreateDetaileAccountCommandHandler(IDetailedAccountsRepository detailedAccountsRepository)
        {
            this.detailedAccountsRepository = detailedAccountsRepository;
        }

        public override async Task<string> HandleAsync(CreatedDetailedAccountCommand command, CancellationToken cancellationToken = default)
        {
            var codeExists = await detailedAccountsRepository.CodeExistsAsync(command.Code, cancellationToken);
            codeExists.IfTrue().Throw(DomainExceptions.DetailedAccountCodeConflictException);

            var detailedAccount = new DetailedAccount(command.Id, command.Code, command.Title, command.Type, command.IsActive);

            await detailedAccountsRepository.AddAsync(detailedAccount, cancellationToken);
            return command.Id;
        }
    }
}
