using App.Core.Domain.Common.Units;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.Units.Commands
{
    public class UpdateUnitCommand : ICommand
    {
        public UpdateUnitCommand(short id, string title, int? version)
        {
            Id = id;
            Title = title;
            Version = version;
        }

        public short Id { get; set; }
        public string Title { get; set; }
        public int? Version { get; set; }
    }

    public class UpdateUnitCommandHandler : ApplicationCommandHandler<UpdateUnitCommand>
    {
        private readonly IUnitsRepository unitsRepository;

        public UpdateUnitCommandHandler(IUnitsRepository unitsRepository)
        {
            this.unitsRepository = unitsRepository;
        }

        public override async Task HandleAsync(UpdateUnitCommand command, CancellationToken cancellationToken = default)
        {
            var unit = await unitsRepository.FindByIdAsync(command.Id, cancellationToken);

            unit.IfNull().Throw<NotFoundException>();

            unit.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            if (unit.Title != command.Title) 
            {
                var titleExists = await unitsRepository.TitleExistsAsync(command.Title, cancellationToken);
                titleExists.IfTrue().Throw(UnitExceptions.UnitTitleConflictException);
            }

            unit.Update(command.Title);
        }
    }
}
