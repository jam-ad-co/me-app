using App.Core.ApplicationServices.Treasury.Receipts.Commands;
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
        public async Task<IActionResult> CreateAsync([FromBody] CreateReceiptRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateReceiptCommand(
                request.Number,
                request.SecondaryNumber,
                request.TransactionDate,
                request.FinancialPeriodId,
                request.Type,
                request.TotalAmount,
                request.Description,
                request.Cashes
                    .Select(x => new CreateReceiptCashDto(
                        x.PredefinedAccountMappingId,
                        x.PredefinedDetailedAccountId,
                        x.ContextualAccountMappingId,
                        x.ContextualDetailedAccountId,
                        x.Amount,
                        x.Description
                    )).ToList()
            );

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }
    }

}
