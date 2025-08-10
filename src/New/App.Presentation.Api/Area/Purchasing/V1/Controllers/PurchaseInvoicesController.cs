using App.Core.ApplicationServices.Purchasing.PurchaseInvoices.Commands;
using App.Framework.AspNetCore;
using Microsoft.AspNetCore.Mvc;
using App.Presentation.Api.Area.Purchasing.V1.Models.PurchaseInvoices;

namespace App.Presentation.Api.Area.Purchase.V1.Controllers
{
    [Area("Purchasing")]
    [Route("api/v1/purchasing/purchase-invoices")]
    public class PurchaseInvoicesController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreatePurchaseInvoiceRequest request, CancellationToken cancellationToken)
        {
            var command = new CreatePurchaseInvoiceCommand(request.Number, request.SecondaryNumber, request.PartyId, 
                request.IssueDate, request.Description, []);

            foreach (var entry in request.Items)
                command.Items.Add(new(entry.ItemId, entry.ItemCode, entry.WarehouseId, entry.UnitId, entry.Quantity, entry.UnitPrice, 
                    entry.DiscountAmount, entry.TaxAmount, entry.DutyAmount, entry.AdditionAmount, entry.Description));

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutAsync([FromRoute] long id, [FromBody] UpdatePurchaseInvoiceRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdatePurchaseInvoiceCommand(id, request.Number, request.SecondaryNumber, request.PartyId, 
                request.IssueDate, request.Description, request.Version, []);

            foreach (var entry in request.Items)
                command.Items.Add(new(entry.id, entry.ItemId, entry.ItemCode, entry.WarehouseId, entry.UnitId, entry.Quantity, entry.UnitPrice,
                    entry.DiscountAmount, entry.TaxAmount, entry.DutyAmount, entry.AdditionAmount, entry.Description, entry.ChangeType));

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] long id, CancellationToken cancellationToken)
        {
            var command = new DeletePurchaseInvoiceCommand(id);
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
