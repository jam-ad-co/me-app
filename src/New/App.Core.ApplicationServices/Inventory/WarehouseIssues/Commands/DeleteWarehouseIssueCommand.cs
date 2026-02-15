using App.Core.Domain.Inventory.WarehouseIssues;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Shared.ApplicationsServices;
using App.Shared.Extensions;

namespace App.Core.ApplicationServices.Inventory.WarehouseIssues.Commands
{
    public class DeleteWarehouseIssueCommand : ICommand 
    {
        public DeleteWarehouseIssueCommand(long id, int? version)
        {
            Id = id;
            Version = version;
        }

        public long Id { get; set; }
        public int? Version { get; set; }
    }

    public class DeleteWarehouseIssueCommandHandler : ApplicationCommandHandler<DeleteWarehouseIssueCommand>
    {
        private readonly IWarehouseIssueRepository warehouseIssueRepository;

        public DeleteWarehouseIssueCommandHandler(IWarehouseIssueRepository warehouseIssueRepository)
        {
            this.warehouseIssueRepository = warehouseIssueRepository;
        }

        public override async Task HandleAsync(DeleteWarehouseIssueCommand command, CancellationToken cancellationToken = default)
        {
            var warehouseIssue = await warehouseIssueRepository.FindByIdAsync(command.Id, cancellationToken);
            if (warehouseIssue == null)
                throw new NotFoundException();

            warehouseIssue.EnsureVersionUnchanged(command.Version);

            //TODO: check StocktakingConflict

            warehouseIssue.Delete();

            await warehouseIssueRepository.RemoveAsync(warehouseIssue, cancellationToken);
        }
    }
}
