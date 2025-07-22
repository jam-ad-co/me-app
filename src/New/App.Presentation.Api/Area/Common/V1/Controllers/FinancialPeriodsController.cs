using App.Core.ApplicationServices.Common.FinancialPeriods.Commands;
using App.Framework.AspNetCore;
using App.Presentation.Api.Area.Common.V1.Models.FinancialPeriods;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Area.Common.V1.Controllers
{
    [Area("Common")]
    [Route("api/v1/common/financial-periods")]
    public class FinancialPeriodsController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateFinancialPeriodRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateFinancialPeriodCommand(request.Title, request.FromDate, request.ToDate);
            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }
    }
}
