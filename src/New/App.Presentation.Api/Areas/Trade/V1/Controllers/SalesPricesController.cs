using App.Core.ApplicationServices.Trade.SalesPrices;
using App.Framework.AspNetCore;
using App.Presentation.Api.Areas.Trade.V1.Models.SalesPrices;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Areas.Trade.V1.Controllers
{
    [Area("Trade")]
    [Route("api/v1/sales/sales-prices")]
    public class SalesPricesController : ApplicationController
    {
        [HttpPut]
        public async Task<IActionResult> PutAsync([FromBody] IEnumerable<CreateOrUpdateSalesPricesRequest> lines, CancellationToken cancellationToken)
        {
            var command = new CreateOrUpdateSalesPricesCommand();

            foreach (var line in lines)
                command.Lines.Add(new(line.ItemmId, line.SaleTypeId, line.UnitId, line.Price, line.Discount));

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteAsync([FromBody] IEnumerable<DeleteSalesPricesRequest> lines, CancellationToken cancellationToken)
        {
            var command = new DeleteSalesPricesCommand();

            foreach (var line in lines)
                command.Lines.Add(new(line.ItemmId, line.SaleTypeId, line.UnitId));

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
