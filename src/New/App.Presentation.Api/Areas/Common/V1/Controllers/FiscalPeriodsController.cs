using App.Core.ApplicationServices.Common.FiscalPeriods.Commands;
using App.Framework.AspNetCore;
using App.Presentation.Api.Areas.Common.V1.Models.FiscalPeriods;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Areas.Common.V1.Controllers
{
    [Area("Common")]
    [Route("api/v1/common/fiscal-periods")]
    public class FiscalPeriodsController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateFiscalPeriodRequest model, CancellationToken cancellationToken)
        {
            var command = new CreateFiscalPeriodCommand(model.Title, model.FromDate, model.ToDate);

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }
    }
}
