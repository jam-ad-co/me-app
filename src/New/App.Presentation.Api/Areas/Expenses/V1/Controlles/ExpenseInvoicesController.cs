using App.Core.ApplicationServices.Expenses.ExpenseInvoices.Commands;
using App.Framework.ApplicationServices;
using App.Framework.AspNetCore;
using App.Shared.AspNetCore;
using App.Presentation.Api.Areas.Expenses.V1.Models.ExpenseInvoices;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Areas.Expenses.V1.Controlles
{
    [Area("Trade")]
    [Route("api/v1/expenses/expense-invoices")]
    public class ExpenseInvoicesController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateExpenseInvoiceRequest model, CancellationToken cancellationToken)
        {
            var command = new CreateExpenseInvoiceCommand(model.Number, model.SecondaryNumber, 
                model.PartyId, model.IssueDate, model.Description);

            foreach (var line in model.Lines)
                command.Lines.Add(new(line.ExpenseId, line.Title, line.GrossAmount, line.DiscountAmount, 
                    line.TaxAmount, line.DutyAmount, line.AdditionAmount, line.Description));

            foreach (var claim in model.Claims)
                command.Claims.Add(new(claim.Key, claim.Value));

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutAsync([FromRoute] long id, [FromBody] UpdateExpenseInvoiceRequest model, CancellationToken cancellationToken)
        {
            var command = new UpdateExpenseInvoiceCommand(id, model.Number, model.SecondaryNumber, model.PartyId,
                model.IssueDate, model.Description, Request.GetIfMatchHeader());

            foreach (var line in model.Lines)
                command.Lines.Add(new(line.Id, line.ExpenseId, line.Title, line.GrossAmount, line.DiscountAmount, 
                    line.TaxAmount, line.DutyAmount, line.AdditionAmount, line.Description, line.ChangeType));

            foreach (var claim in model.Claims)
                command.Claims.Add(new(claim.Id, claim.Key, claim.Value, claim.ChangeType));

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] long id, CancellationToken cancellationToken)
        {
            var command = new DeleteExpenseInvoiceCommand(id, Request.GetIfMatchHeader());

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
