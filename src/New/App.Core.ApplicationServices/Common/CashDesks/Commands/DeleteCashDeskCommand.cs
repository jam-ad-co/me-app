using App.Core.Domain.Common.CashDesks;
using App.Core.Domain.Common.Nodes;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.CashDesks.Commands
{
    public class DeleteCashDeskCommand : ICommand
    {
        public DeleteCashDeskCommand(int id, int? version)
        {
            Id = id;
            Version = version;
        }

        public int Id { get; set; }
        public int? Version { get; set; }
    }

    public class DeleteCashDeskCommandHandler : ApplicationCommandHandler<DeleteCashDeskCommand>
    {
        private readonly ICashDesksRepository cashDesksRepository;
        private readonly INodesRepository nodesRepository;

        public DeleteCashDeskCommandHandler(ICashDesksRepository cashDesksRepository, 
            INodesRepository nodesRepository)
        {
            this.cashDesksRepository = cashDesksRepository;
            this.nodesRepository = nodesRepository;
        }

        public override async Task HandleAsync(DeleteCashDeskCommand command, CancellationToken cancellationToken = default)
        {
            var node = await nodesRepository.GetByIdAsync(command.Id, cancellationToken);
            var cashDesk = await cashDesksRepository.GetByIdAsync(command.Id, cancellationToken);

            (node is null || cashDesk is null).IfTrue().Throw<NotFoundException>();

            cashDesk.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            cashDesk.Delete();
            node.Delete();

            await cashDesksRepository.RemoveAsync(cashDesk, cancellationToken);
            await nodesRepository.RemoveAsync(node, cancellationToken);
        }
    }
}
