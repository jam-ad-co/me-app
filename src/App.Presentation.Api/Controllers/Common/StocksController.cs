using App.Core.ApplicationServices.Stocks.Commands;
using App.Core.ApplicationServices.Stocks.Queries;
using App.Framework.ApplicationServices;
using App.Presentation.Api.Controllers.Common.Models.Stocks;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Controllers.Common
{
    [ApiController]
    [Route("api/stocks")]
    public class StocksController : ControllerBase
    {
        private readonly CommandPipeline commandPipeline;
        private readonly QueryPipeline queryPipeline;

        public StocksController(CommandPipeline commandPipeline,
                                QueryPipeline queryPipeline)
        {
            this.commandPipeline = commandPipeline;
            this.queryPipeline = queryPipeline;
        }

        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateStockModel model, CancellationToken cancellationToken)
        {
            var command = new CreateStockCommand(model.Code, model.Title);
            var result = await commandPipeline.SendAsync(command, cancellationToken);

            return Ok(new
            {
                Id = result
            });
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutAsync([FromRoute] long id, [FromBody] UpdateStockModel model, CancellationToken cancellationToken)
        {
            var command = new UpdateStockCommand(id, model.Code, model.Title, model.Version);
            await commandPipeline.SendAsync(command, cancellationToken);

            return NoContent();
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] long id, CancellationToken cancellationToken)
        {
            var command = new DeleteStockCommand(id);
            await commandPipeline.SendAsync(command, cancellationToken);

            return NoContent();
        }

        [HttpPatch("{id:long}/set-default")]
        public async Task<IActionResult> SetDefaultAsync([FromRoute] long id, CancellationToken cancellationToken)
        {
            var command = new SetDefaultStockCommand(id);
            await commandPipeline.SendAsync(command, cancellationToken);

            return NoContent();
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetAsync([FromRoute] long id, CancellationToken cancellationToken)
        {
            var query = new GetStockByIdQuery(id);
            var result = await queryPipeline.SendAsync(query, cancellationToken);

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAsync(CancellationToken cancellationToken)
        {
            var query = new GetAllStocksQuery();
            var result = await queryPipeline.SendAsync(query, cancellationToken);

            return Ok(result);
        }
    }
}
