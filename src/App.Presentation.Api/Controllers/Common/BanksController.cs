using App.Core.ApplicationServices.Banks.Commands;
using App.Core.ApplicationServices.Banks.Queries;
using App.Framework.ApplicationServices;
using App.Presentation.Api.Controllers.Common.Models.Banks;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Controllers.Common
{
    [ApiController]
    [Route("api/banks")]
    public class BanksController : ControllerBase
    {
        private readonly CommandPipeline commandPipeline;
        private readonly QueryPipeline queryPipeline;

        public BanksController(CommandPipeline commandPipeline,
            QueryPipeline queryPipeline)
        {
            this.commandPipeline = commandPipeline;
            this.queryPipeline = queryPipeline;
        }

        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateBankModel model, CancellationToken cancellationToken)
        {
            var command = new CreateBankCommand(model.Title);
            var result = await commandPipeline.SendAsync(command, cancellationToken);

            return Ok(new
            {
                Id = result
            });
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutAsync([FromRoute] long id, [FromBody] UpdateBankModel model, CancellationToken cancellationToken)
        {
            var command = new UpdateBankCommand(id, model.Title, model.Version);
            var result = await commandPipeline.SendAsync(command, cancellationToken);

            return NoContent();
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] long id, CancellationToken cancellationToken)
        {
            var command = new DeleteBankCommand(id);
            var result = await commandPipeline.SendAsync(command, cancellationToken);

            return NoContent();
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetAsync([FromRoute] long id, CancellationToken cancellationToken)
        {
            var query = new GetBankByIdQuery(id);
            var result = await queryPipeline.SendAsync(query, cancellationToken);
            
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAsync(CancellationToken cancellationToken)
        {
            var query = new GetAllBanksQuery();
            var result = await queryPipeline.SendAsync(query, cancellationToken);

            return Ok(result);
        }
    }
}
