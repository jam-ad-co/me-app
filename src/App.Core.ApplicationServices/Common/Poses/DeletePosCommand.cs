using App.Core.ApplicationsServices;
using App.Core.Domain.Common.Poses;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Common.Poses
{
    public class DeletePosCommand : ICommand
    {
        public DeletePosCommand(short id)
        {
            Id = id;
        }

        public short Id { get; set; }
    }

    public class DeletePosCommandHandler : ApplicationCommandHandler<DeletePosCommand>
    {
        private readonly IPosesRepository posesRepository;

        public DeletePosCommandHandler(IPosesRepository posesRepository)
        {
            this.posesRepository = posesRepository;
        }

        public override async Task HandleAsync(DeletePosCommand command, CancellationToken cancellationToken = default)
        {
            var pos = await posesRepository.GetAsync(command.Id, cancellationToken);
            pos.IfNull().Throw<NotFoundException>();

            pos.Delete();

            await posesRepository.RemoveAsync(pos, cancellationToken);
        }
    }
}
