using App.Core.Domain.Units.Contracts;
using App.Core.Domain.Units.Exceptions;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Throw;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Units.Commands
{
    public class UpdateUnitCommandHandler : CommandHandler<UpdateUnitCommand>
    {
        private readonly IUnitsRepository unitsRepository;

        public UpdateUnitCommandHandler(IUnitsRepository unitsRepository)
        {
            this.unitsRepository = unitsRepository;
        }

        public override async Task HandleAsync(UpdateUnitCommand command, CancellationToken cancellationToken = default)
        {
            var unit = await unitsRepository.GetAsync(command.Id, cancellationToken);

            unit.IfNull().Throw<NotFoundException>();

            (command.Version != unit.Version).IfTrue().Throw<ConcurrencyException>();

            var nameIsDuplicate = await unitsRepository.TitleExistsAsync(unit.Id, command.Title, cancellationToken);
            nameIsDuplicate.IfTrue().Throw<UnitTitleConflictException>();

            unit.Update(command.Title);
        }
    }
}
