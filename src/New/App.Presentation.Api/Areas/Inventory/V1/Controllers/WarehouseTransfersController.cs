using App.Core.ApplicationServices.Inventory.WarehouseTransfers.Commands;
using App.Framework.AspNetCore;
using App.Presentation.Api.Areas.Inventory.V1.Models.WarehouseTransfers;
using Microsoft.AspNetCore.Mvc;
using App.Shared.AspNetCore;

namespace App.Presentation.Api.Areas.Inventory.V1.Controllers
{

    [Area("Trade")]
    [Route("api/v1/inventory/warehouse-transfers")]
    public class WarehouseTransfersController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateWarehouseTransferRequest model, CancellationToken cancellationToken)
        {
            var command = new CreateWarehouseTransferCommand(model.Number, model.FromWarehouseId, 
                model.ToWarehouseId, model.IssueDate, model.Description);

            foreach (var line in model.Lines)
                command.Lines.Add(new(line.ItemId, line.ItemCode, line.UnitId, line.Quantity, line.Description));

            foreach (var claim in model.Claims)
                command.Claims.Add(new(claim.Key, claim.Value));

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutAsync([FromRoute] long id, [FromBody] UpdateWarehouseTransferRequest model, CancellationToken cancellationToken)
        {
            var command = new UpdateWarehouseTransferCommand(id, model.Number, model.FromWarehouseId,
                model.ToWarehouseId, model.IssueDate, model.Description, Request.GetIfMatchHeader());

            foreach (var line in model.Lines)
                command.Lines.Add(new(line.Id, line.ItemId, line.ItemCode, line.UnitId, line.Quantity, line.Description, line.ChangeType));

            foreach (var claim in model.Claims)
                command.Claims.Add(new(claim.Id, claim.Key, claim.Value, claim.ChangeType));

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] long id, CancellationToken cancellationToken)
        {
            var command = new DeleteWarehouseTransferCommand(id, Request.GetIfMatchHeader());

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
