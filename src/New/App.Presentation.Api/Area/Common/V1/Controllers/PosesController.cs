using App.Core.ApplicationServices.Common.Poses.Commands;
using App.Framework.AspNetCore;
using App.Presentation.Api.Area.Common.V1.Models.Poses;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Area.Common.V1.Controllers
{
    [Area("Common")]
    [Route("api/v1/common/poses")]
    public class PosesController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreatePosRequest request, CancellationToken cancellationToken)
        {
            var command = new CreatePosCommand(request.Code, request.Title, request.TerminalNumber, request.IsActive, request.BankAccountId);
            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutAsync([FromRoute] int id, [FromBody] UpdatePosRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdatePosCommand(id, request.Code, request.Title, request.TerminalNumber, request.IsActive, request.BankAccountId, request.Version);
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] int id, CancellationToken cancellationToken)
        {
            var command = new DeletePosCommand(id);
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
