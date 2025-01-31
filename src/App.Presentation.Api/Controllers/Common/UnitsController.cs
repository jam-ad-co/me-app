using App.Core.ApplicationServices.Units.Commands;
using App.Core.ApplicationServices.Units.Queries;
using App.Framework.ApplicationServices;
using App.Presentation.Api.Controllers.Common.Models.Units;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Controllers.Common
{
    [ApiController]
    [Route("api/units")]
    public class UnitsController : ControllerBase
    {
        private readonly CommandPipeline commandPipeline;
        private readonly QueryPipeline queryPipeline;

        public UnitsController(CommandPipeline commandPipeline,
            QueryPipeline queryPipeline)
        {
            this.commandPipeline = commandPipeline;
            this.queryPipeline = queryPipeline;
        }

        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateUnitModel model, CancellationToken cancellationToken)
        {
            var command = new CreateUnitCommand(model.Title);
            var result = await commandPipeline.SendAsync(command, cancellationToken);

            return Ok(new { Id = result });
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutAsync([FromRoute] long id, [FromBody] UpdateUnitModel model, CancellationToken cancellationToken)
        {
            var command = new UpdateUnitCommand(id, model.Title, model.Version);
            await commandPipeline.SendAsync(command, cancellationToken);

            return NoContent();
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] long id, CancellationToken cancellationToken)
        {
            var command = new DeleteUnitCommand(id);
            await commandPipeline.SendAsync(command, cancellationToken);

            return NoContent();
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetAsync([FromRoute] long id, CancellationToken cancellationToken)
        {
            var query = new GetUnitByIdQuery(id);
            var result = await queryPipeline.SendAsync(query, cancellationToken);

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAsync(CancellationToken cancellationToken)
        {
            var query = new GetAllUnitsQuery();
            var result = await queryPipeline.SendAsync(query, cancellationToken);

            return Ok(result);
        }
    }

}
