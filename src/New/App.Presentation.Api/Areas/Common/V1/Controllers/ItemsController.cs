using App.Core.ApplicationServices.Common.BankAccounts.Commands;
using App.Core.ApplicationServices.Common.Items.Commands;
using App.Framework.AspNetCore;
using App.Presentation.Api.Areas.Common.V1.Models.BankAccounts;
using App.Presentation.Api.Areas.Common.V1.Models.Items;
using App.Shared.AspNetCore;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Areas.Common.V1.Controllers
{
    [Area("Common")]
    [Route("api/v1/common/items")]
    public class ItemsController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateItemRequest model, CancellationToken cancellationToken)
        {
            var command = new CreateItemCommand(model.Code, model.Title, model.Type, model.BaseUnitId, model.DefaultTaxPercent,
                model.DefaultDutyPercent, model.IsExemptFromPurchaseTaxesAndDuties, model.IsExemptFromSalesTaxesAndDuties,
                model.MinimumStockLevel, model.MaximumStockLevel, model.Description, model.IsActive, model.DefaultWarehouseId, [], []);

            foreach (var entry in model.ExtraCodes)
                command.ExtraCodes.Add(new(entry.Code, entry.UnitId));

            foreach (var entry in model.ExtraUnits)
                command.ExtraUnits.Add(new(entry.UnitId, entry.ConversionRate));

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutAsync([FromRoute] int id, [FromBody] UpdateItemRequest model, CancellationToken cancellationToken)
        {
            var command = new UpdateItemCommand(id, model.Code, model.Title, model.BaseUnitId, model.DefaultTaxPercent,
                model.DefaultDutyPercent, model.IsExemptFromPurchaseTaxesAndDuties, model.IsExemptFromSalesTaxesAndDuties,
                model.MinimumStockLevel, model.MaximumStockLevel, model.Description, model.IsActive, model.DefaultWarehouseId,
                [], [], Request.GetIfMatchHeader());

            foreach (var entry in model.ExtraCodes)
                command.ExtraCodes.Add(new(entry.Id, entry.Code, entry.UnitId, entry.ChangeType));

            foreach (var entry in model.ExtraUnits)
                command.ExtraUnits.Add(new(entry.Id, entry.UnitId, entry.ConversionRate, entry.ChangeType));

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpPut("{id:int}/openings")]
        public async Task<IActionResult> PutOpningQunatityAsync([FromRoute] int id, [FromBody] UpdateItemOpeningQuantityRequest model, CancellationToken cancellationToken)
        {
            var command = new UpdateItemOpeningQuantityCommand(id, model.WarehouseId, model.Quantity, model.PurchasePrice);

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] int id, CancellationToken cancellationToken)
        {
            var command = new DeleteItemCommand(id, Request.GetIfMatchHeader());
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
