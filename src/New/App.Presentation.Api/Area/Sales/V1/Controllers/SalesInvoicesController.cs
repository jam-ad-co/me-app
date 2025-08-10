using App.Core.ApplicationServices.Sales.SalesInvoices.Commands;
using App.Framework.AspNetCore;
using App.Presentation.Api.Area.Sales.V1.Models.SalesInvoices;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Area.Sales.V1.Controllers
{
    [Area("Sales")]
    [Route("api/v1/sales/sales-invoices")]
    public class SalesInvoicesController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateSalesInvoiceRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateSalesInvoiceCommand(request.Number, request.PartyId, request.SaleTypeId, request.IssueDate, 
                request.ExtraDiscountAmount, request.Description);

            foreach (var entry in request.Items)
                command.Items.Add(new(entry.ItemId, entry.ItemCode, entry.WarehouseId, entry.UnitId, entry.Quantity, entry.UnitPrice, 
                    entry.DiscountAmount, entry.TaxAmount, entry.DutyAmount, entry.AdditionAmount, entry.Description));

            foreach (var claim in request.Claims)
                command.Claims.Add(new(claim.key, claim.value));

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutAsync([FromRoute] long id, [FromBody] UpdateSalesInvoiceRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateSalesInvoiceCommand(id, request.Number, request.PartyId, request.SaleTypeId, request.IssueDate,
                request.ExtraDiscountAmount, request.Description, request.Version);

            foreach (var entry in request.Items)
                command.Items.Add(new(entry.id, entry.ItemId, entry.ItemCode, entry.WarehouseId, entry.UnitId, entry.Quantity, entry.UnitPrice,
                    entry.DiscountAmount, entry.TaxAmount, entry.DutyAmount, entry.AdditionAmount, entry.Description, entry.ChangeType));

            foreach (var claim in request.Claims)
                command.Claims.Add(new(claim.id, claim.key, claim.value, claim.ChangeType));

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] long id, CancellationToken cancellationToken)
        {
            var command = new DeleteSalesInvoiceCommand(id);
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
