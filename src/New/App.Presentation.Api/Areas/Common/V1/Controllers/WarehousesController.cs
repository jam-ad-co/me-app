using App.Core.ApplicationServices.Common.Warehouses.Commands;
using App.Framework.ApplicationServices;
using App.Framework.AspNetCore;
using App.Presentation.Api.Areas.Common.V1.Models.Warehouses;
using App.Shared.AspNetCore;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Areas.Common.V1.Controllers
{
    [Area("Common")]
    [Route("api/v1/common/warehouses")]
    public class WarehousesController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateOrUpdateWarehouseRequest model, CancellationToken cancellationToken)
        {
            var command = new CreateWarehouseCommand(model.Code, model.Title, model.IsActive);
            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutAsync([FromRoute] short id, [FromBody] CreateOrUpdateWarehouseRequest model, CancellationToken cancellationToken)
        {
            var command = new UpdateWarehouseCommand(id, model.Code, model.Title, model.IsActive, Request.GetIfMatchHeader());
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] short id, CancellationToken cancellationToken)
        {
            var command = new DeleteWarehouseCommand(id, Request.GetIfMatchHeader());

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }

}
