using App.Core.Domain.Accounting.DetailedAccounts;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Accounting.DetailedAccounts.Command
{
    public class CreateDetailedAccountCommand : ICommand<int>
    {
        public CreateDetailedAccountCommand(int id, string code, string title, DetailedAccountType type, bool isActive, long referenceId)
        {
            Id = id;
            Code = code;
            Title = title;
            Type = type;
            IsActive = isActive;
            ReferenceId = referenceId;
        }

        public int Id { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public DetailedAccountType Type { get; set; }
        public bool IsActive { get; set; }
        public long ReferenceId { get; set; }
    }

    public class CreateDetailedAccountCommandHandler : CommandHandler<CreateDetailedAccountCommand, int>
    {
        private readonly IDetailedAccountsRepository detailedAccountsRepository;

        public CreateDetailedAccountCommandHandler(IDetailedAccountsRepository detailedAccountsRepository)
        {
            this.detailedAccountsRepository = detailedAccountsRepository;
        }

        public override async Task<int> HandleAsync(CreateDetailedAccountCommand command, CancellationToken cancellationToken = default)
        {
            var codeExists = await detailedAccountsRepository.CodeExistsAsync(command.Code, cancellationToken);
            codeExists.IfTrue().Throw(DetailedAccountExceptions.DetailedAccountCodeConflictException);

            var detailedAccount = new DetailedAccount(command.Id, command.Code, command.Title, command.Type, command.IsActive, command.ReferenceId);

            await detailedAccountsRepository.AddAsync(detailedAccount, cancellationToken);

            return detailedAccount.Id;
        }
    }
}
