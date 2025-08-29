using App.Core.ApplicationServices.Common.Units.Commands;
using App.Framework.ApplicationServices;
using App.Framework.AspNetCore;
using App.Presentation.Api.Areas.Common.V1.Models.Units;
using App.Shared.AspNetCore;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Areas.Common.V1.Controllers
{
    [Area("Common")]
    [Route("api/v1/common/units")]
    public class UnitsController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateOrUpdateUnitRequest model, CancellationToken cancellationToken)
        {
            var command = new CreateUnitCommand(model.Title);
            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutAsync([FromRoute] short id, [FromBody] CreateOrUpdateUnitRequest model, CancellationToken cancellationToken)
        {
            var command = new UpdateUnitCommand(id, model.Title, Request.GetIfMatchHeader());
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] short id, CancellationToken cancellationToken)
        {
            var command = new DeleteUnitCommand(id, Request.GetIfMatchHeader());

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
