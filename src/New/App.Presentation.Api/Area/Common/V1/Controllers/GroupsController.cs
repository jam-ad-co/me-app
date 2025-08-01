using App.Core.ApplicationServices.Common.Groups.Commands;
using App.Framework.AspNetCore;
using App.Presentation.Api.Area.Common.V1.Models.Groups;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Area.Common.V1.Controllers
{
    [Area("Common")]
    [Route("api/v1/common/groups")]
    public class GroupsController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateGroupRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateGroupCommand(request.Title, request.Type);
            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutAsync([FromRoute] short id, [FromBody] UpdateGroupRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateGroupCommand(id, request.Title, request.Version);
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] short id, CancellationToken cancellationToken)
        {
            var command = new DeleteGroupCommand(id);
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
