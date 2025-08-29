using App.Core.ApplicationServices.Common.CashDesks.Commands;
using App.Framework.ApplicationServices;
using App.Framework.AspNetCore;
using App.Presentation.Api.Areas.Common.V1.Models.CashDesks;
using App.Shared.AspNetCore;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Areas.Common.V1.Controllers
{
    [Area("Common")]
    [Route("api/v1/common/cash-desks")]
    public class CashDesksController : ApplicationController 
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateCashDeskRequest model, CancellationToken cancellationToken)
        {
            var command = new CreateCashDeskCommand(model.Code, model.Title, model.IsActive, model.OpeningBalance);
            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutAsync([FromRoute] short id, [FromBody] UpdateCashDeskRequest model, CancellationToken cancellationToken)
        {
            var command = new UpdateCashDeskCommand(id, model.Code, model.Title, model.IsActive, Request.GetIfMatchHeader());
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpPut("{id:int}/openings")]
        public async Task<IActionResult> PutOpningBalanceAsync([FromRoute] int id, [FromBody] UpdateCashDeskOpeningBalanceRequest model, CancellationToken cancellationToken)
        {
            var command = new UpdateCashDeskOpeningBalanceCommand(id, model.OpeningBalance, Request.GetIfMatchHeader());

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] short id, CancellationToken cancellationToken)
        {
            var command = new DeleteCashDeskCommand(id, Request.GetIfMatchHeader());
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
