using App.Core.ApplicationServices.Treasury.Receipts.Commands;
using App.Framework.ApplicationServices;
using App.Framework.AspNetCore;
using App.Presentation.Api.Area.Treasury.V1.Models.Receipts;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Area.Treasury.V1.Controllers
{
    [Area("Treasury")]
    [Route("api/v1/treasury/receipts")]
    public class ReceiptsController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateReceiptRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateReceiptCommand(request.Number, request.SecondaryNumber, request.PartyId, request.IssueDate, 
                request.IsOpening, request.Description);

            foreach (var item in request.Cashes)
                command.Cashes.Add(new(item.CashDeskId, item.Amount, item.Description));

            foreach (var item in request.PosTransactions)
                command.PosTransactions.Add(new(item.PosId, item.IssueDate, item.ReferenceNumber, item.Amount, item.Description));

            foreach (var item in request.BankTransfers)
                command.BankTransfers.Add(new(item.BankAccountId, item.IssueDate, item.ReferenceNumber, item.Amount, item.Description));

            foreach (var item in request.Discounts)
                command.Discounts.Add(new(item.Amount, item.Description));

            foreach (var item in request.Checks)
                command.Checks.Add(new(item.CashDeskId, item.BankId, item.Number, item.SecondaryNumber, item.Serial, item.BranchTitle, item.BranchCode, 
                    item.AccountNumber, item.AccountOwner, item.DueDate, item.Amount, item.Description));

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutAsync([FromRoute] long id, [FromBody] UpdateReceiptRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateReceiptCommand(id, request.Number, request.SecondaryNumber, request.PartyId, request.IssueDate, 
                request.Description, request.Version);

            foreach (var item in request.Cashes)
                command.CashLines.Add(new(item.id, item.CashDeskId, item.Amount, item.Description, item.ChangeType));

            foreach (var item in request.PosTransactions)
                command.PosLines.Add(new(item.id, item.PosId, item.IssueDate, item.ReferenceNumber, item.Amount, item.Description, item.ChangeType));

            foreach (var item in request.BankTransfers)
                command.BankTransferLines.Add(new(item.Id, item.BankAccountId, item.IssueDate, item.ReferenceNumber, item.Amount, item.Description, item.ChangeType));

            foreach (var item in request.Discounts)
                command.DiscountLines.Add(new(item.Id, item.Amount, item.Description, item.ChangeType));

            foreach (var item in request.Checks)
                command.Checks.Add(new(item.Id, item.CashDeskId, item.BankId, item.Number, item.SecondaryNumber, item.Serial, item.BranchTitle, item.BranchCode,
                    item.AccountNumber, item.AccountOwner, item.DueDate, item.Amount, item.Description, item.ChangeType));

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] long id, CancellationToken cancellationToken)
        {
            var command = new DeleteReceiptCommand(id);
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
