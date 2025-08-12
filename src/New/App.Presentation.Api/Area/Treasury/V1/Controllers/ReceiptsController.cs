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
            var command = new CreateReceiptCommand(request.Number, request.SecondaryNumber, request.PartyId, request.IssueDate, request.Description);

            foreach (var line in request.CashLines)
                command.CashLines.Add(new(line.CashDeskId, line.Amount, line.Description));

            foreach (var line in request.PosLines)
                command.PosLines.Add(new(line.PosId, line.IssueDate, line.ReferenceNumber, line.Amount, line.Description));

            foreach (var line in request.BankTransferLines)
                command.BankTransferLines.Add(new(line.BankAccountId, line.IssueDate, line.ReferenceNumber, line.Amount, line.Description));

            foreach (var line in request.DiscountLines)
                command.DiscountLines.Add(new(line.Amount, line.Description));

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutAsync([FromRoute] long id, [FromBody] UpdateReceiptRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateReceiptCommand(id, request.Number, request.SecondaryNumber, request.PartyId, request.IssueDate, 
                request.Description, request.Version);

            foreach (var line in request.CashLines)
                command.CashLines.Add(new(line.id, line.CashDeskId, line.Amount, line.Description, line.ChangeType));

            foreach (var line in request.PosLines)
                command.PosLines.Add(new(line.id, line.PosId, line.IssueDate, line.ReferenceNumber, line.Amount, line.Description, line.ChangeType));

            foreach (var line in request.BankTransferLines)
                command.BankTransferLines.Add(new(line.Id, line.BankAccountId, line.IssueDate, line.ReferenceNumber, line.Amount, line.Description, line.ChangeType));

            foreach (var line in request.DiscountLines)
                command.DiscountLines.Add(new(line.Id, line.Amount, line.Description, line.ChangeType));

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
