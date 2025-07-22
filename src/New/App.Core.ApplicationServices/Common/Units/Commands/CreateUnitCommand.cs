using App.Core.Domain.Common.Units;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.Units.Commands
{
    public class CreateUnitCommand : ICommand<long>
    {
        public CreateUnitCommand(string title)
        {
            Title = title;
        }

        public string Title { get; set; }
    }

    public class CreateUnitCommandHandler : ApplicationCommandHandler<CreateUnitCommand, long>
    {
        private readonly IUnitsRepository unitsRepository;

        public CreateUnitCommandHandler(IUnitsRepository unitsRepository)
        {
            this.unitsRepository = unitsRepository;
        }

        public override async Task<long> HandleAsync(CreateUnitCommand command, CancellationToken cancellationToken = default)
        {
            var titleExists = await unitsRepository.TitleExistsAsync(command.Title, cancellationToken);
            titleExists.IfTrue().Throw(UnitExceptions.UnitTitleConflictException);

            var id = await unitsRepository.GenerateNextIdAsync(cancellationToken);
            var unit = new Unit(id, command.Title);

            await unitsRepository.AddAsync(unit, cancellationToken);

            return id;
        }
    }
}
