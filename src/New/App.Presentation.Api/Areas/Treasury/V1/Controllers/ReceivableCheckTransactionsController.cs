using App.Core.ApplicationServices.Treasury.ReceivableCheckTransactions.Commands;
using App.Framework.ApplicationServices;
using App.Framework.AspNetCore;
using App.Presentation.Api.Areas.Treasury.V1.Models.ReceivableCheckTransactions;
using App.Shared.AspNetCore;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Areas.Treasury.V1.Controllers
{
    [Area("Treasury")]
    [Route("api/v1/treasury/receivable-check-transactions")]
    public class ReceivableCheckTransactionsController : ApplicationController 
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateReceivableCheckTransactionRequest model, CancellationToken cancellationToken)
        {
            var command = new CreateReceivableCheckTransactionCommand(model.Number, model.SecondaryNumber, model.ReceivableCheckId, 
                model.Type, model.DebtorNodeId, model.IssueDate, model.Description);

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] long id, CancellationToken cancellationToken)
        {
            var command = new DeleteReceivableCheckTransactionCommand(id, Request.GetIfMatchHeader());

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
