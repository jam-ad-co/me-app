using App.Core.Domain.Common.Poses;
using App.Framework.ApplicationServices;
using App.Shared.ApplicationsServices;
using App.Shared.Extensions;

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
        private readonly IPosRepository posRepository;

        public DeletePosCommandHandler(IPosRepository posRepository)
        {
            this.posRepository = posRepository;
        }

        public override async Task HandleAsync(DeletePosCommand command, CancellationToken cancellationToken = default)
        {
            var pos = await posRepository.FindOrThrowAsync(command.Id, cancellationToken);

            pos.EnsureVersionUnchanged(command.Version);

            pos.Delete();

            await posRepository.RemoveAsync(pos, cancellationToken);
        }
    }
}
