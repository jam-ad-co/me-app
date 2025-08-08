using App.Core.ApplicationServices.Sales.Invoices;
using App.Framework.AspNetCore;
using App.Presentation.Api.Area.Sales.V1.Models.Invoices;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Area.Sales.V1.Controllers
{
    [Area("Sales")]
    [Route("api/v1/sales/invoices")]
    public class InvoicesController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateInvoiceRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateInvoiceCommand(request.Number, request.PartyId, request.SaleTypeId, request.IssueDate, 
                request.ExtraDiscountAmount, request.Description, []);

            foreach (var entry in request.Items)
                command.Items.Add(new(entry.ItemId, entry.ItemCode, entry.WarehouseId, entry.UnitId, entry.Quantity, entry.UnitPrice, 
                    entry.DiscountAmount, entry.TaxAmount, entry.DutyAmount, entry.AdditionAmount, entry.Description));

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutAsync([FromRoute] long id, [FromBody] UpdateInvoiceRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateInvoiceCommand(id, request.Number, request.PartyId, request.SaleTypeId, request.IssueDate,
                request.ExtraDiscountAmount, request.Description, request.Version, []);

            foreach (var entry in request.Items)
                command.Items.Add(new(entry.id, entry.ItemId, entry.ItemCode, entry.WarehouseId, entry.UnitId, entry.Quantity, entry.UnitPrice,
                    entry.DiscountAmount, entry.TaxAmount, entry.DutyAmount, entry.AdditionAmount, entry.Description, entry.ChangeType));

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] long id, CancellationToken cancellationToken)
        {
            var command = new DeleteInvoiceCommand(id);
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
