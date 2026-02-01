using App.Core.ApplicationServices.Trade.PurchaseReturnInvoices.Commands;
using App.Framework.AspNetCore;
using App.Shared.AspNetCore;
using App.Presentation.Api.Areas.Trade.V1.Models.PurchaseReturnInvoices;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Areas.Trade.V1.Controllers
{
    [Area("Trade")]
    [Route("api/v1/purchasing/purchase-return-invoices")]
    public class PurchaseReturnInvoicesController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreatePurchaseReturnInvoiceRequest model, CancellationToken cancellationToken)
        {
            var command = new CreatePurchaseReturnInvoiceCommand(model.Number, model.SecondaryNumber, model.PartyId,
                model.IssueDate, model.Description, []);

            foreach (var entry in model.Items)
                command.Items.Add(new(entry.ItemId, entry.ItemCode, entry.WarehouseId, entry.UnitId, entry.Quantity, entry.UnitPrice,
                    entry.DiscountAmount, entry.TaxAmount, entry.DutyAmount, entry.AdditionAmount, entry.Description));

            foreach (var claim in model.Claims)
                command.Claims.Add(new(claim.key, claim.value));

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutAsync([FromRoute] long id, [FromBody] UpdatePurchaseReturnInvoiceRequest model, CancellationToken cancellationToken)
        {
            var command = new UpdatePurchaseReturnInvoiceCommand(id, model.Number, model.SecondaryNumber, model.PartyId,
                model.IssueDate, model.Description, Request.GetIfMatchHeader(), []);

            foreach (var entry in model.Items)
                command.Items.Add(new(entry.id, entry.ItemId, entry.ItemCode, entry.WarehouseId, entry.UnitId, entry.Quantity, entry.UnitPrice,
                    entry.DiscountAmount, entry.TaxAmount, entry.DutyAmount, entry.AdditionAmount, entry.Description, entry.ChangeType));

            foreach (var claim in model.Claims)
                command.Claims.Add(new(claim.id, claim.key, claim.value, claim.ChangeType));

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] long id, CancellationToken cancellationToken)
        {
            var command = new DeletePurchaseReturnInvoiceCommand(id, Request.GetIfMatchHeader());

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
