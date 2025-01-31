using App.Core.ApplicationServices.Categories.Commands;
using App.Core.ApplicationServices.Categories.Queries;
using App.Core.Domain.Categories.Entities;
using App.Framework.ApplicationServices;
using App.Presentation.Api.Controllers.Common.Models.Categories;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Controllers.Common
{
    [ApiController]
    [Route("api/party-categories")]
    public class PartyCategoriesController : ControllerBase
    {
        private readonly CommandPipeline commandPipeline;
        private readonly QueryPipeline queryPipeline;

        public PartyCategoriesController(CommandPipeline commandPipeline, QueryPipeline queryPipeline)
        {
            this.commandPipeline = commandPipeline;
            this.queryPipeline = queryPipeline;
        }

        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateCategoryModel model, CancellationToken cancellationToken)
        {
            var command = new CreateCategoryCommand(model.Title, CategoryType.Party);
            var result = await commandPipeline.SendAsync(command, cancellationToken);

            return Ok(new { Id = result });
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutAsync([FromRoute] long id, [FromBody] UpdateCategoryModel model, CancellationToken cancellationToken)
        {
            var command = new UpdateCategoryCommand(id, model.Title, CategoryType.Party, model.Version);
            await commandPipeline.SendAsync(command, cancellationToken);

            return NoContent();
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] long id, CancellationToken cancellationToken)
        {
            var command = new DeleteCategoryCommand(id);
            await commandPipeline.SendAsync(command, cancellationToken);

            return NoContent();
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetAsync([FromRoute] long id, CancellationToken cancellationToken)
        {
            var query = new GetCategoryByIdQuery(id);
            var result = await queryPipeline.SendAsync(query, cancellationToken);

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAsync(CancellationToken cancellationToken)
        {
            var query = new GetAllCategoriesQuery(CategoryType.Party);
            var result = await queryPipeline.SendAsync(query, cancellationToken);

            return Ok(result);
        }
    }


}
