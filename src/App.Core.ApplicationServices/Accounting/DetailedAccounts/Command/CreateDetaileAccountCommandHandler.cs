using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Accounting.DetailedAccounts.Contracts;
using App.Core.Domain.Accounting.DetailedAccounts.Entites;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Accounting.DetailedAccounts.Command
{
    public class CreateDetaileAccountCommandHandler : CommandHandler<CreatedDetailedAccountCommand, long> 
    {
        private readonly IDetailedAccountsRepository detailedAccountsRepository;

        public CreateDetaileAccountCommandHandler(IDetailedAccountsRepository detailedAccountsRepository)
        {
            this.detailedAccountsRepository = detailedAccountsRepository;
        }

        public override async Task<long> HandleAsync(CreatedDetailedAccountCommand command, CancellationToken cancellationToken = default)
        {
            var codeExists = await detailedAccountsRepository.CodeExistsAsync(command.Code, cancellationToken);
            codeExists.IfTrue().Throw(DomainExceptions.DetailedAccountCodeConflictException);

            var id = await detailedAccountsRepository.GenerateNextIdAsync(cancellationToken);
            var detailedAccount = new DetailedAccount(id, command.Code, command.Title, command.Type, command.IsActive);

            await detailedAccountsRepository.AddAsync(detailedAccount, cancellationToken);
            return id;
        }
    }
}
