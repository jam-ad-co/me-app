using App.Core.ApplicationServices.Common.FiscalPeriods.Commands;
using App.Framework.AspNetCore;
using App.Presentation.Api.Area.Common.V1.Models.FiscalPeriods;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Area.Common.V1.Controllers
{
    [Area("Common")]
    [Route("api/v1/common/fiscal-periods")]
    public class FiscalPeriodsController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateFiscalPeriodRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateFiscalPeriodCommand(request.Title, request.FromDate, request.ToDate);
            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }
    }
}
