using App.Core.ApplicationServices.Treasury.PayableChecks.Commands;
using App.Framework.AspNetCore;
using App.Presentation.Api.Areas.Treasury.V1.Models.PayableChecks;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Areas.Treasury.V1.Controllers
{
    [Area("Treasury")]
    [Route("api/v1/treasury/payable-checks")]
    public class PayableChecksController : ApplicationController
    {
        [HttpPost("{id:long}/clear")]
        public async Task<IActionResult> ClearAsync([FromRoute] long id, [FromBody] ClearPayableCheckRequest model, CancellationToken cancellationToken) 
        {
            var command = new ClearPayableCheckCommand(id, model.Number, model.SecondaryNumber,
                model.IssueDate, model.Description);

            var result = await CommandPipeline.SendAsync(command, cancellationToken);
            return ApiResponse.Ok(result);
        }

        [HttpPost("{id:long}/return")]
        public async Task<IActionResult> ClearAsync([FromRoute] long id, [FromBody] ReturnPayableCheckRequest model, CancellationToken cancellationToken)
        {
            var command = new ReturnPayableCheckCommand(id, model.Number, model.SecondaryNumber,
                model.IssueDate, model.Description);

            var result = await CommandPipeline.SendAsync(command, cancellationToken);
            return ApiResponse.Ok(result);
        }

        [HttpDelete("{id:long}/transactions/{transactionId:long}")]
        public async Task<IActionResult> ClearAsync([FromRoute] long id, [FromRoute] long transactionId, CancellationToken cancellationToken)
        {
            var command = new DeletePayableCheckTransactionCommand(id, transactionId);

            await CommandPipeline.SendAsync(command, cancellationToken);
            return ApiResponse.NoContent();
        }
    }
}
