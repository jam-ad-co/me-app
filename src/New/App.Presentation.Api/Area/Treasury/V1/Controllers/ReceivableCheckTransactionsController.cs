using App.Core.ApplicationServices.Treasury.ReceivableCheckTransactions.Commands;
using App.Framework.ApplicationServices;
using App.Framework.AspNetCore;
using App.Presentation.Api.Area.Treasury.V1.Models.ReceivableCheckTransactions;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Area.Treasury.V1.Controllers
{
    [Area("Treasury")]
    [Route("api/v1/treasury/receivable-check-transactions")]
    public class ReceivableCheckTransactionsController : ApplicationController 
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateReceivableCheckTransactionRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateReceivableCheckTransactionCommand(request.Number, request.SecondaryNumber, request.ReceivableCheckId, 
                request.Type, request.DebtorNodeId, request.IssueDate, request.Description);

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] long id, CancellationToken cancellationToken)
        {
            var command = new DeleteReceivableCheckTransactionCommand(id);
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
