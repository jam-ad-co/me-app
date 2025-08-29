using App.Core.ApplicationServices.Common.Poses.Commands;
using App.Framework.AspNetCore;
using App.Presentation.Api.Areas.Common.V1.Models.Poses;
using App.Shared.AspNetCore;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Areas.Common.V1.Controllers
{
    [Area("Common")]
    [Route("api/v1/common/poses")]
    public class PosesController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateOrUpdatePosRequest model, CancellationToken cancellationToken)
        {
            var command = new CreatePosCommand(model.Code, model.Title, model.TerminalNumber, model.IsActive, model.BankAccountId);
            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutAsync([FromRoute] int id, [FromBody] CreateOrUpdatePosRequest model, CancellationToken cancellationToken)
        {
            var command = new UpdatePosCommand(id, model.Code, model.Title, model.TerminalNumber, model.IsActive, 
                model.BankAccountId, Request.GetIfMatchHeader());
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] int id, CancellationToken cancellationToken)
        {
            var command = new DeletePosCommand(id, Request.GetIfMatchHeader());

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
