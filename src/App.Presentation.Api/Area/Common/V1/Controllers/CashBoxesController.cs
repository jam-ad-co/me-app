using App.Core.ApplicationServices.Common.CashBoxes.Commands;
using App.Framework.AspNetCore;
using App.Presentation.Api.Area.Common.V1.Models.CashBoxes;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Area.Common.V1.Controllers
{
    [Area("Common")]
    [Route("api/v1/common/cash-boxes")]
    public class CashBoxesController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateCashBoxRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateCashBoxCommand(request.Code, request.Title, request.IsActive, request.OpeningBalance, request.OpeningDate);
            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutAsync([FromRoute] short id, [FromBody] UpdateCashBoxRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateCashBoxCommand(id, request.Code, request.Title, request.IsActive, request.Version);
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] short id, CancellationToken cancellationToken)
        {
            var command = new DeleteCashBoxCommand(id);
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
