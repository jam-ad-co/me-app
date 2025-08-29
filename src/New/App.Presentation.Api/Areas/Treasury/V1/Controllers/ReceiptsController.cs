using App.Core.ApplicationServices.Treasury.Receipts.Commands;
using App.Framework.ApplicationServices;
using App.Framework.AspNetCore;
using App.Presentation.Api.Areas.Treasury.V1.Models.Receipts;
using App.Shared.AspNetCore;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Areas.Treasury.V1.Controllers
{
    [Area("Treasury")]
    [Route("api/v1/treasury/receipts")]
    public class ReceiptsController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateReceiptRequest model, CancellationToken cancellationToken)
        {
            var command = new CreateReceiptCommand(model.Number, model.SecondaryNumber, model.PartyId, model.IssueDate, 
                model.IsOpening, model.Description);

            foreach (var item in model.Cashes)
                command.Cashes.Add(new(item.CashDeskId, item.Amount, item.Description));

            foreach (var item in model.PosTransactions)
                command.PosTransactions.Add(new(item.PosId, item.IssueDate, item.ReferenceNumber, item.Amount, item.Description));

            foreach (var item in model.BankTransfers)
                command.BankTransfers.Add(new(item.BankAccountId, item.IssueDate, item.ReferenceNumber, item.Amount, item.Description));

            foreach (var item in model.Discounts)
                command.Discounts.Add(new(item.Amount, item.Description));

            foreach (var item in model.Checks)
                command.Checks.Add(new(item.CashDeskId, item.BankId, item.Number, item.SecondaryNumber, item.Serial, item.BranchTitle, item.BranchCode, 
                    item.AccountNumber, item.AccountOwner, item.DueDate, item.Amount, item.Description));

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutAsync([FromRoute] long id, [FromBody] UpdateReceiptRequest model, CancellationToken cancellationToken)
        {
            var command = new UpdateReceiptCommand(id, model.Number, model.SecondaryNumber, model.PartyId, model.IssueDate, 
                model.Description, Request.GetIfMatchHeader());

            foreach (var item in model.Cashes)
                command.CashLines.Add(new(item.id, item.CashDeskId, item.Amount, item.Description, item.ChangeType));

            foreach (var item in model.PosTransactions)
                command.PosLines.Add(new(item.id, item.PosId, item.IssueDate, item.ReferenceNumber, item.Amount, item.Description, item.ChangeType));

            foreach (var item in model.BankTransfers)
                command.BankTransferLines.Add(new(item.Id, item.BankAccountId, item.IssueDate, item.ReferenceNumber, item.Amount, item.Description, item.ChangeType));

            foreach (var item in model.Discounts)
                command.DiscountLines.Add(new(item.Id, item.Amount, item.Description, item.ChangeType));

            foreach (var item in model.Checks)
                command.Checks.Add(new(item.Id, item.CashDeskId, item.BankId, item.Number, item.SecondaryNumber, item.Serial, item.BranchTitle, item.BranchCode,
                    item.AccountNumber, item.AccountOwner, item.DueDate, item.Amount, item.Description, item.ChangeType));

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] long id, CancellationToken cancellationToken)
        {
            var command = new DeleteReceiptCommand(id, Request.GetIfMatchHeader());

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
