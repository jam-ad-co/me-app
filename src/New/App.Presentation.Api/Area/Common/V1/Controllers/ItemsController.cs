using App.Core.ApplicationServices.Common.Items.Commands;
using App.Framework.AspNetCore;
using App.Presentation.Api.Area.Common.V1.Models.Items;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Area.Common.V1.Controllers
{
    [Area("Common")]
    [Route("api/v1/common/items")]
    public class ItemsController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateItemRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateItemCommand(request.Code, request.Title, request.Type, request.PrimaryUnitId, request.DefaultTaxPercent,
                request.DefaultDutyPercent, request.IsExemptFromPurchaseTaxesAndDuties, request.IsExemptFromSalesTaxesAndDuties,
                request.MinimumStockLevel, request.MaximumStockLevel, request.Description, request.IsActive, request.DefaultWarehouseId, [], []);

            foreach (var entry in request.ExtraCodes)
                command.ExtraCodes.Add(new(entry.Code, entry.UnitId));

            foreach (var entry in request.ExtraUnits)
                command.ExtraUnits.Add(new(entry.UnitId, entry.ConversionRate));

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutAsync([FromRoute] int id, [FromBody] UpdateItemRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateItemCommand(id, request.Code, request.Title, request.PrimaryUnitId, request.DefaultTaxPercent,
                request.DefaultDutyPercent, request.IsExemptFromPurchaseTaxesAndDuties, request.IsExemptFromSalesTaxesAndDuties,
                request.MinimumStockLevel, request.MaximumStockLevel, request.Description, request.IsActive, request.DefaultWarehouseId,
                [], [], request.Version);

            foreach (var entry in request.ExtraCodes)
                command.ExtraCodes.Add(new(entry.Id, entry.Code, entry.UnitId, entry.ChangeType));

            foreach (var entry in request.ExtraUnits)
                command.ExtraUnits.Add(new(entry.Id, entry.UnitId, entry.ConversionRate, entry.ChangeType));

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] int id, CancellationToken cancellationToken)
        {
            var command = new DeleteItemCommand(id);
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
