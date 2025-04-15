using App.Core.Domain.Accounting.DetailedAccounts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Accounting.DetailedAccounts.Command
{
    public class DeleteDetailedAccountCommand : ICommand
    {
        public DeleteDetailedAccountCommand(int id)
        {
            Id = id;
        }

        public int Id { get; set; }
    }

    public class DeleteDetailedAccountCommandHandler : CommandHandler<DeleteDetailedAccountCommand>
    {
        private readonly IDetailedAccountsRepository detailedAccountsRepository;

        public DeleteDetailedAccountCommandHandler(IDetailedAccountsRepository detailedAccountsRepository)
        {
            this.detailedAccountsRepository = detailedAccountsRepository;
        }

        public override async Task HandleAsync(DeleteDetailedAccountCommand command, CancellationToken cancellationToken = default)
        {
            var detailedAccount = await detailedAccountsRepository.GetAsync(command.Id, cancellationToken);
            detailedAccount.IfNull().Throw<NotFoundException>();

            detailedAccount.Delete();

            await detailedAccountsRepository.RemoveAsync(detailedAccount, cancellationToken);
        }
    }
}
