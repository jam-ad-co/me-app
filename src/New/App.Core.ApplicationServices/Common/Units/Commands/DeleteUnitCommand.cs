using App.Core.Domain.Common.Units;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.Units.Commands
{
    public class DeleteUnitCommand : ICommand
    {
        public DeleteUnitCommand(short id, int? version)
        {
            Id = id;
            Version = version;
        }

        public short Id { get; set; }
        public int? Version { get; set; }
    }

    public class DeleteUnitCommandHandler : ApplicationCommandHandler<DeleteUnitCommand>
    {
        private readonly IUnitsRepository unitsRepository;

        public DeleteUnitCommandHandler(IUnitsRepository unitsRepository)
        {
            this.unitsRepository = unitsRepository;
        }

        public override async Task HandleAsync(DeleteUnitCommand command, CancellationToken cancellationToken = default)
        {
            var unit = await unitsRepository.FindByIdAsync(command.Id, cancellationToken);
            
            unit.IfNull().Throw<NotFoundException>();

            unit.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            unit.Delete();

            await unitsRepository.RemoveAsync(unit, cancellationToken);
        }
    }
}
