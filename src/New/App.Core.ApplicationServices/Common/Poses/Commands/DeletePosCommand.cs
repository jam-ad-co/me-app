using App.Core.Domain.Common.Nodes;
using App.Core.Domain.Common.Poses;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.Poses.Commands
{
    public class DeletePosCommand : ICommand
    {
        public DeletePosCommand(int id, int? version)
        {
            Id = id;
            Version = version;
        }

        public int Id { get; set; }
        public int? Version { get; set; }
    }

    public class DeletePosCommandHandler : ApplicationCommandHandler<DeletePosCommand>
    {
        private readonly IPosesRepository posesRepository;
        private readonly INodesRepository nodesRepository;

        public DeletePosCommandHandler(IPosesRepository posesRepository,
            INodesRepository nodesRepository)
        {
            this.posesRepository = posesRepository;
            this.nodesRepository = nodesRepository;
        }

        public override async Task HandleAsync(DeletePosCommand command, CancellationToken cancellationToken = default)
        {
            var node = await nodesRepository.GetByIdAsync(command.Id, cancellationToken);
            var pos = await posesRepository.GetByIdAsync(command.Id, cancellationToken);

            (node is null || pos is null).IfTrue().Throw<NotFoundException>();

            pos.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            pos.Delete();
            node.Delete();

            await posesRepository.RemoveAsync(pos, cancellationToken);
            await nodesRepository.RemoveAsync(node, cancellationToken);
        }
    }
}
