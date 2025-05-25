using App.Core.ApplicationServices.Common.SaleTypes.Commands;
using App.Framework.ApplicationServices;
using App.Framework.AspNetCore;
using App.Presentation.Api.Area.Common.V1.Models.Banks;
using App.Presentation.Api.Area.Common.V1.Models.SaleTypes;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Area.Common.V1.Controllers
{
    [Area("Common")]
    [Route("api/v1/common/sale-types")]
    public class SaleTypesController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateSaleTypeModel model, CancellationToken cancellationToken)
        {
            var command = new CreateSaleTypeCommand(model.Title);
            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutAsync([FromRoute] short id, [FromBody] UpdateSaleTypeModel model, CancellationToken cancellationToken)
        {
            var command = new UpdateSaleTypeCommand(id, model.Title, model.Version);
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] short id, CancellationToken cancellationToken)
        {
            var command = new DeleteSaleTypeCommand(id);
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
