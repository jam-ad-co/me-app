using App.Core.ApplicationServices.Common.CashDesks.Commands;
using App.Framework.ApplicationServices;
using App.Framework.AspNetCore;
using App.Presentation.Api.Area.Common.V1.Models.CashDesks;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Area.Common.V1.Controllers
{
    [Area("Common")]
    [Route("api/v1/common/cash-desks")]
    public class CashDesksController : ApplicationController 
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateCashDeskRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateCashDeskCommand(request.Code, request.Title, request.IsActive, request.OpeningBalance);
            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutAsync([FromRoute] short id, [FromBody] UpdateCashDeskRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateCashDeskCommand(id, request.Code, request.Title, request.IsActive, request.Version);
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpPut("{id:int}/openings")]
        public async Task<IActionResult> PutOpningBalanceAsync([FromRoute] int id, [FromBody] UpdateCashDeskOpeningBalanceRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateCashDeskOpeningBalanceCommand(id, request.OpeningBalance, request.Version);

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] short id, CancellationToken cancellationToken)
        {
            var command = new DeleteCashDeskCommand(id);
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
