using App.Core.Domain.Units.Contracts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Units.Commands
{
    public class DeleteUnitCommandHandler : CommandHandler<DeleteUnitCommand>
    {
        private readonly IUnitsRepository unitsRepository;

        public DeleteUnitCommandHandler(IUnitsRepository unitsRepository)
        {
            this.unitsRepository = unitsRepository;
        }

        public override async Task HandleAsync(DeleteUnitCommand command, CancellationToken cancellationToken = default)
        {
            var unit = await unitsRepository.GetAsync(command.Id, cancellationToken);
            unit.IfNull().Throw<NotFoundException>();

            unit.Delete();

            await unitsRepository.RemoveAsync(unit);
        }
    }
}
