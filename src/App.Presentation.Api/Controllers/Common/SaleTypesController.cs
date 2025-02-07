using App.Core.ApplicationServices.SaleTypes.Commands;
using App.Core.ApplicationServices.SaleTypes.Queries;
using App.Framework.ApplicationServices;
using App.Presentation.Api.Controllers.Common.Models.SaleTypes;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Controllers.Common
{
    [ApiController]
    [Route("api/sale-types")]
    public class SaleTypesController : ControllerBase
    {
        private readonly CommandPipeline commandPipeline;
        private readonly QueryPipeline queryPipeline;

        public SaleTypesController(CommandPipeline commandPipeline, QueryPipeline queryPipeline)
        {
            this.commandPipeline = commandPipeline;
            this.queryPipeline = queryPipeline;
        }

        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateSaleTypeModel model, CancellationToken cancellationToken)
        {
            var command = new CreateSaleTypeCommand(model.Title);
            var result = await commandPipeline.SendAsync(command, cancellationToken);

            return Ok(new { Id = result });
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutAsync([FromRoute] long id, [FromBody] UpdateSaleTypeModel model, CancellationToken cancellationToken)
        {
            var command = new UpdateSaleTypeCommand(id, model.Title, model.Version);
            await commandPipeline.SendAsync(command, cancellationToken);

            return NoContent();
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] long id, CancellationToken cancellationToken)
        {
            var command = new DeleteSaleTypeCommand(id);
            await commandPipeline.SendAsync(command, cancellationToken);

            return NoContent();
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetAsync([FromRoute] long id, CancellationToken cancellationToken)
        {
            var query = new GetSaleTypeByIdQuery(id);
            var result = await queryPipeline.SendAsync(query, cancellationToken);

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAsync(CancellationToken cancellationToken)
        {
            var query = new GetAllSaleTypesQuery();
            var result = await queryPipeline.SendAsync(query, cancellationToken);

            return Ok(result);
        }
    }

}
