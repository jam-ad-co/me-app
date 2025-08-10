using App.Core.Domain.Common.Warehouses;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.Warehouses.Commands
{
    public class DeleteWarehouseCommand : ICommand
    {
        public DeleteWarehouseCommand(short id)
        {
            Id = id;
        }

        public short Id { get; set; }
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
            var warehouse = await warehousesRepository.GetAsync(command.Id, cancellationToken);
            warehouse.IfNull().Throw<NotFoundException>();

            warehouse.Delete();

            await warehousesRepository.RemoveAsync(warehouse);
        }
    }
}
