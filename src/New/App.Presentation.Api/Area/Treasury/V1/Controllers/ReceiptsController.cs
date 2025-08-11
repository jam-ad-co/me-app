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

            foreach (var item in request.CashItems)
                command.CashItems.Add(new(item.CashDeskId, item.Amount, item.Description));

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutAsync([FromRoute] long id, [FromBody] UpdateReceiptRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateReceiptCommand(id, request.Number, request.SecondaryNumber, request.PartyId, request.IssueDate, 
                request.Description, request.Version);

            foreach (var item in request.CashItems)
                command.CashItems.Add(new(item.id, item.CashDeskId, item.Amount, item.Description, item.ChangeType));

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
