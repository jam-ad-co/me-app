using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Common.Nodes;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.BankAccounts.Commands
{
    public class DeleteBankAccountCommand : ICommand
    {
        public DeleteBankAccountCommand(int id, int? version)
        {
            Id = id;
            Version = version;
        }

        public int Id { get; set; }
        public int? Version { get; set; }
    }

    public class DeleteBankAccountCommandHandler : ApplicationCommandHandler<DeleteBankAccountCommand>
    {
        private readonly IBankAccountsRepository bankAccountsRepository;
        private readonly INodesRepository nodesRepository;

        public DeleteBankAccountCommandHandler(IBankAccountsRepository bankAccountsRepository,
            INodesRepository nodesRepository)
        {
            this.bankAccountsRepository = bankAccountsRepository;
            this.nodesRepository = nodesRepository;
        }

        public override async Task HandleAsync(DeleteBankAccountCommand command, CancellationToken cancellationToken = default)
        {
            var node = await nodesRepository.GetByIdAsync(command.Id, cancellationToken);
            var bankAccount = await bankAccountsRepository.GetByIdAsync(command.Id, cancellationToken);

            (node is null || bankAccount is null).IfTrue().Throw<NotFoundException>();

            bankAccount.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            bankAccount.Delete();
            node.Delete();

            await bankAccountsRepository.RemoveAsync(bankAccount, cancellationToken);
            await nodesRepository.RemoveAsync(node, cancellationToken);
        }
    }
}
