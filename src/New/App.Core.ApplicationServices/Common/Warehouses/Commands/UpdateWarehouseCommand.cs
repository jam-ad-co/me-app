using App.Core.Domain.Common.Warehouses;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.Warehouses.Commands
{
    public class UpdateWarehouseCommand : ICommand
    {
        public UpdateWarehouseCommand(short id, string code, string title, bool isActive, int? version)
        {
            Id = id;
            Code = code;
            Title = title;
            IsActive = isActive;
            Version = version;
        }

        public short Id { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }
        public int? Version { get; set; }
    }

    public class UpdateWarehouseCommandHandler : ApplicationCommandHandler<UpdateWarehouseCommand>
    {
        private readonly IWarehousesRepository warehousesRepository;

        public UpdateWarehouseCommandHandler(IWarehousesRepository warehousesRepository)
        {
            this.warehousesRepository = warehousesRepository;
        }

        public override async Task HandleAsync(UpdateWarehouseCommand command, CancellationToken cancellationToken = default)
        {
            var warehouse = await warehousesRepository.FindByIdAsync(command.Id, cancellationToken);
            warehouse.IfNull().Throw<NotFoundException>();

            warehouse.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            if (string.IsNullOrWhiteSpace(command.Code))
                command.Code = warehouse.Code;

            if (command.Code != warehouse.Code)
            {
                var codeExists = await warehousesRepository.CodeExistsAsync(command.Code, cancellationToken);
                codeExists.IfTrue().Throw(WarehouseExceptions.WarehouseCodeConflictException());
            }

            if (command.Title != warehouse.Title)
            {
                var titleExists = await warehousesRepository.TitleExistsAsync(command.Title, cancellationToken);
                titleExists.IfTrue().Throw(WarehouseExceptions.WarehouseTitleConflictException());
            }

            warehouse.Update(command.Code, command.Title, command.IsActive);
        }
    }
}
