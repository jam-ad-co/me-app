using App.Core.Domain.Units.Contracts;
using App.Core.Domain.Units.Entities;
using App.Core.Domain.Units.Exceptions;
using App.Framework.ApplicationServices;
using App.Framework.Throw;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Units.Commands
{
    public class CreateUnitCommandHandler : CommandHandler<CreateUnitCommand, long>
    {
        private readonly IUnitsRepository unitsRepository;

        public CreateUnitCommandHandler(IUnitsRepository unitsRepository)
        {
            this.unitsRepository = unitsRepository;
        }

        public override async Task<long> HandleAsync(CreateUnitCommand command, CancellationToken cancellationToken = default)
        {
            var nameIsDuplicate = await unitsRepository.TitleExistsAsync(command.Title, cancellationToken);
            nameIsDuplicate.IfTrue().Throw<UnitTitleConflictException>();

            var id = await unitsRepository.GenerateNextIdAsync(cancellationToken);
            var unit = new Unit(id, command.Title);

            await unitsRepository.AddAsync(unit, cancellationToken);

            return id;
        }
    }
}
