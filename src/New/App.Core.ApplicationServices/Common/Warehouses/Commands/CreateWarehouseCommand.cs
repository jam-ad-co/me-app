using App.Core.Domain.Common.Warehouses;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.Warehouses.Commands
{
    public class CreateWarehouseCommand : ICommand<short>
    {
        public CreateWarehouseCommand(string code, string title, bool isActive)
        {
            Code = code;
            Title = title;
            IsActive = isActive;
        }

        public string Code { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateWarehouseCommandHandler : ApplicationCommandHandler<CreateWarehouseCommand, short>
    {
        private readonly IWarehousesRepository warehousesRepository;

        public CreateWarehouseCommandHandler(IWarehousesRepository warehousesRepository)
        {
            this.warehousesRepository = warehousesRepository;
        }

        public override async Task<short> HandleAsync(CreateWarehouseCommand command, CancellationToken cancellationToken = default)
        {
            var codeExists = await warehousesRepository.CodeExistsAsync(command.Code, cancellationToken);
            codeExists.IfTrue().Throw(WarehouseExceptions.WarehouseCodeConflictException());

            var titleExists = await warehousesRepository.TitleExistsAsync(command.Title, cancellationToken);
            titleExists.IfTrue().Throw(WarehouseExceptions.WarehouseTitleConflictException());

            if (string.IsNullOrWhiteSpace(command.Code))
                command.Code = await warehousesRepository.GenerateNextCodeAsync(0, cancellationToken);

            var id = await warehousesRepository.GenerateNextIdAsync(cancellationToken);
            var warehouse = new Warehouse(id, command.Code, command.Title, command.IsActive);

            await warehousesRepository.AddAsync(warehouse, cancellationToken);

            return id;
        }
    }
}
