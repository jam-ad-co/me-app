using App.Core.ApplicationServices.Common.Warehouses.Commands;
using App.Framework.ApplicationServices;
using App.Framework.AspNetCore;
using App.Presentation.Api.Area.Common.V1.Models.Warehouses;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Area.Common.V1.Controllers
{
    [Area("Common")]
    [Route("api/v1/common/warehouses")]
    public class WarehousesController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateWarehouseRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateWarehouseCommand(request.Code, request.Title, request.IsActive);
            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutAsync([FromRoute] short id, [FromBody] UpdateWarehouseRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateWarehouseCommand(id, request.Code, request.Title, request.IsActive, request.Version);
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] short id, CancellationToken cancellationToken)
        {
            var command = new DeleteWarehouseCommand(id);
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }

}
