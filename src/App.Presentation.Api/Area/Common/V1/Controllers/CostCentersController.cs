using App.Core.ApplicationServices.Common.CostCenters.Commands;
using App.Framework.AspNetCore;
using App.Presentation.Api.Area.Common.V1.Models.CostCenter;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Area.Common.V1.Controllers
{
    [Area("CostCenter")]
    [Route("api/v1/common/cost-centers")]
    public class CostCentersController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateCostCenterRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateCostCenterCommand(request.Code, request.Title, request.IsActive);
            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutAsync([FromRoute] short id, [FromBody] UpdateCostCenterRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateCostCenterCommand(id, request.Code, request.Title, request.IsActive, request.Version);
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] short id, CancellationToken cancellationToken)
        {
            var command = new DeleteCostCenterCommand(id);
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
