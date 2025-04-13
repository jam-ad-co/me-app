using App.Core.ApplicationServices.Units.Commands;
using App.Core.ApplicationServices.Units.Queries;
using App.Framework.ApplicationServices;
using App.Framework.AspNetCore;
using App.Presentation.Api.Controllers.Common.Models.Units;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Controllers.Common
{
    [Route("api/units")]
    public class UnitsController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateUnitRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateUnitCommand(request.Title);
            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutAsync([FromRoute] long id, [FromBody] UpdateUnitRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateUnitCommand(id, request.Title, request.Version);
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] long id, CancellationToken cancellationToken)
        {
            var command = new DeleteUnitCommand(id);
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetAsync([FromRoute] long id, CancellationToken cancellationToken)
        {
            var query = new GetUnitByIdQuery(id);
            var result = await QueryPipeline.SendAsync(query, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAsync(CancellationToken cancellationToken)
        {
            var query = new GetAllUnitsQuery();
            var result = await QueryPipeline.SendAsync(query, cancellationToken);

            return ApiResponse.Ok(result);
        }
    }

}
