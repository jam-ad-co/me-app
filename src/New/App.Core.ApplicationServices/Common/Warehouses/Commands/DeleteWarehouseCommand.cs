using App.Core.Domain.Common.Warehouses;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.Warehouses.Commands
{
    public class DeleteWarehouseCommand : ICommand
    {
        public DeleteWarehouseCommand(short id, int? version)
        {
            Id = id;
            Version = version;
        }

        public short Id { get; set; }
        public int? Version { get; set; }
    }

    public class DeleteWarehouseCommandHandler : ApplicationCommandHandler<DeleteWarehouseCommand>
    {
        private readonly IWarehousesRepository warehousesRepository;

        public DeleteWarehouseCommandHandler(IWarehousesRepository warehousesRepository)
        {
            this.warehousesRepository = warehousesRepository;
        }

        public override async Task HandleAsync(DeleteWarehouseCommand command, CancellationToken cancellationToken = default)
        {
            var warehouse = await warehousesRepository.FindByIdAsync(command.Id, cancellationToken);
            
            warehouse.IfNull().Throw<NotFoundException>();

            warehouse.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            warehouse.Delete();

            await warehousesRepository.RemoveAsync(warehouse);
        }
    }
}
