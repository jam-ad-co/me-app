using App.Core.ApplicationServices.Trade.SalesProformaInvoices.Commands;
using App.Framework.AspNetCore;
using App.Shared.AspNetCore;
using App.Presentation.Api.Areas.Trade.V1.Models.SalesProformaInvoices;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Areas.Trade.V1.Controllers
{
    [Area("Trade")]
    [Route("api/v1/sales/sales-proforma-invoices")]
    public class SalesProformaInvoicesController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateSalesProformaInvoiceRequest model, CancellationToken cancellationToken)
        {
            var command = new CreateSalesProformaInvoiceCommand(model.Number, model.PartyId, model.SaleTypeId,
                model.IssueDate, model.ExpireDate, model.Description);

            foreach (var entry in model.Items)
                command.Items.Add(new(entry.ItemId, entry.ItemCode, entry.UnitId, entry.Quantity, entry.UnitPrice,
                    entry.DiscountAmount, entry.TaxAmount, entry.DutyAmount, entry.AdditionAmount, entry.Description));

            foreach (var claim in model.Claims)
                command.Claims.Add(new(claim.key, claim.value));

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutAsync([FromRoute] long id, [FromBody] UpdateSalesProformaInvoiceRequest model, CancellationToken cancellationToken)
        {
            var command = new UpdateSalesProformaInvoiceCommand(id, model.Number, model.PartyId, model.SaleTypeId,
                model.IssueDate, model.ExpireDate, model.Description, Request.GetIfMatchHeader());

            foreach (var entry in model.Items)
                command.Items.Add(new(entry.id, entry.ItemId, entry.ItemCode, entry.UnitId, entry.Quantity, entry.UnitPrice,
                    entry.DiscountAmount, entry.TaxAmount, entry.DutyAmount, entry.AdditionAmount, entry.Description, entry.ChangeType));

            foreach (var claim in model.Claims)
                command.Claims.Add(new(claim.id, claim.key, claim.value, claim.ChangeType));

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] long id, CancellationToken cancellationToken)
        {
            var command = new DeleteSalesProformaInvoiceCommand(id, Request.GetIfMatchHeader());

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
