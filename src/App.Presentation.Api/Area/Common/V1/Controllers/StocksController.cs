using App.Core.ApplicationServices.Common.Stocks.Commands;
using App.Framework.ApplicationServices;
using App.Framework.AspNetCore;
using App.Presentation.Api.Area.Common.V1.Models.Stocks;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Area.Common.V1.Controllers
{
    [Area("Common")]
    [Route("api/v1/common/stocks")]
    public class StocksController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateStockRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateStockCommand(request.Code, request.Title, request.IsActive);
            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutAsync([FromRoute] short id, [FromBody] UpdateStockRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateStockCommand(id, request.Code, request.Title, request.IsActive, request.Version);
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] short id, CancellationToken cancellationToken)
        {
            var command = new DeleteStockCommand(id);
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }

}
