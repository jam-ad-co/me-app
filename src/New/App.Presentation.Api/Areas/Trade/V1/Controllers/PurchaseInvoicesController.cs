using App.Framework.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using App.Presentation.Api.Areas.Trade.V1.Models.PurchaseInvoices;
using App.Core.ApplicationServices.Trade.PurchaseInvoices.Commands;
using App.Shared.AspNetCore;

namespace App.Presentation.Api.Areas.Trade.V1.Controllers
{
    [Area("Trade")]
    [Route("api/v1/purchasing/purchase-invoices")]
    public class PurchaseInvoicesController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreatePurchaseInvoiceRequest model, CancellationToken cancellationToken)
        {
            var command = new CreatePurchaseInvoiceCommand(model.Number, model.SecondaryNumber, model.PartyId,
                model.IssueDate, model.Description);

            foreach (var entry in model.Items)
                command.Items.Add(new(entry.ItemId, entry.ItemCode, entry.WarehouseId, entry.UnitId, entry.Quantity, entry.UnitPrice,
                    entry.DiscountAmount, entry.TaxAmount, entry.DutyAmount, entry.AdditionAmount, entry.Description));

            foreach (var claim in model.Claims)
                command.Claims.Add(new(claim.key, claim.value));

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutAsync([FromRoute] long id, [FromBody] UpdatePurchaseInvoiceRequest model, CancellationToken cancellationToken)
        {
            var command = new UpdatePurchaseInvoiceCommand(id, model.Number, model.SecondaryNumber, model.PartyId,
                model.IssueDate, model.Description, Request.GetIfMatchHeader());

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
            var command = new DeletePurchaseInvoiceCommand(id, Request.GetIfMatchHeader());

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
