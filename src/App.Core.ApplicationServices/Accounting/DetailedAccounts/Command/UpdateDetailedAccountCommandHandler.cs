using App.Core.Domain.Accounting.Accounts.Entities;
using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Accounting.DetailedAccounts.Contracts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Accounting.DetailedAccounts.Command
{
    public class UpdateDetailedAccountCommandHandler : CommandHandler<UpdateDetailedAccountCommand>
    {
        private readonly IDetailedAccountsRepository detailedAccountsRespository;

        public UpdateDetailedAccountCommandHandler(IDetailedAccountsRepository detailedAccountsRespository)
        {
            this.detailedAccountsRespository = detailedAccountsRespository;
        }

        public override async Task HandleAsync(UpdateDetailedAccountCommand command, CancellationToken cancellationToken = default)
        {
            var detailedAccount = await detailedAccountsRespository.GetAsync(command.Id, cancellationToken);
            detailedAccount.IfNull().Throw<NotFoundException>();
            detailedAccount.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            var codeExists = await detailedAccountsRespository.CodeExistsAsync(command.Id, command.Code, cancellationToken);
            codeExists.IfTrue().Throw(DomainExceptions.DetailedAccountCodeConflictException);

            detailedAccount.Update(command.Code, command.Title, command.Type, command.IsActive);

            await detailedAccountsRespository.UpdateAsync(detailedAccount, cancellationToken);
        }
    }
}
