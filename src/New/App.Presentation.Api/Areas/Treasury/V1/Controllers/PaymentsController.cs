using App.Core.ApplicationServices.Treasury.Payments.Commands;
using App.Core.Domain.Treasury.Payments.Types;
using App.Framework.AspNetCore;
using App.Presentation.Api.Areas.Treasury.V1.Models.Payments;
using App.Shared.AspNetCore;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Areas.Treasury.V1.Controllers
{
    [Area("Treasury")]
    [Route("api/v1/treasury/payments")]
    public class PaymentsController : ApplicationController 
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreatePaymentRequest model, CancellationToken cancellationToken)
        {
            var command = new CreatePaymentCommand(model.Number, model.SecondaryNumber, model.DetailAccountId,
                model.IssueDate, Liability.Instance, model.Description);

            foreach (var cash in model.Cashes ?? [])
                command.Cashes.Add(new(cash.CashDeskId, cash.Amount, cash.Description));

            foreach (var bankTransfer in model.BankTransfers ?? [])
                command.BankTransfers.Add(new(bankTransfer.BankAccountId, bankTransfer.ReferenceNumber,
                    bankTransfer.IssueDate, bankTransfer.Amount, bankTransfer.Description));

            foreach (var check in model.Checks ?? [])
                command.Checks.Add(new(check.Number, check.SecondaryNumber, check.Serial,
                    check.BankAccountId, check.Amount, check.DueDate, check.Description));

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] long id, CancellationToken cancellationToken) 
        {
            var command = new DeletePaymentCommand(id, Request.GetIfMatchHeader());

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
