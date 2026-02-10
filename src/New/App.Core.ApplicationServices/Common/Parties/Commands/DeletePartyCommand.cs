using App.Core.Domain.Common.Nodes;
using App.Core.Domain.Common.Parties;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.Parties.Commands
{
    public class DeletePartyCommand : ICommand
    {
        public DeletePartyCommand(int id, int? version)
        {
            Id = id;
            Version = version;
        }

        public int Id { get; set; }
        public int? Version { get; set; }
    }

    public class DeletePartyCommandHandler : ApplicationCommandHandler<DeletePartyCommand>
    {
        private readonly IPartiesRepository partiesRepository;
        private readonly INodesRepository nodesRepository;

        public DeletePartyCommandHandler(IPartiesRepository partiesRepository,
            INodesRepository nodesRepository)
        {
            this.partiesRepository = partiesRepository;
            this.nodesRepository = nodesRepository;
        }

        public override async Task HandleAsync(DeletePartyCommand command, CancellationToken cancellationToken = default)
        {
            var node = await nodesRepository.GetByIdAsync(command.Id, cancellationToken);
            var party = await partiesRepository.GetByIdAsync(command.Id, cancellationToken);

            (node is null || party is null).IfTrue().Throw<NotFoundException>();

            party.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            party.Delete();
            node.Delete();

            await partiesRepository.RemoveAsync(party, cancellationToken);
            await nodesRepository.RemoveAsync(node, cancellationToken);
        }
    }
}
