using App.Core.ApplicationServices.Core.Identity.Commands;
using App.Framework.AspNetCore;
using App.Presentation.Api.Areas.Core.V1.Models.Identity;
using App.Shared.AspNetCore;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Areas.Core.V1.Controllers
{
    [Area("Core")]
    [Route("api/v1/core/users")]
    public class UsersController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateUserRequest model, CancellationToken cancellationToken)
        {
            var command = new CreateUserCommand(model.UserName, model.DisplayName, model.Password, model.Email,
                model.EmailConfirmed, model.PhoneNumber, model.PhoneNumberConfirmed, model.IsActive);

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutAsync([FromRoute] int id, [FromBody] UpdateUserRequest model, CancellationToken cancellationToken)
        {
            var command = new UpdateUserCommand(id, model.UserName, model.DisplayName, model.Email, model.EmailConfirmed, 
                model.PhoneNumber, model.PhoneNumberConfirmed, model.IsActive, Request.GetIfMatchHeader());

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpPut("{id:int}/permissions")]
        public async Task<IActionResult> PutPermissionAsync([FromRoute] int id, [FromBody] UpdateUserPermissionsRequest model, CancellationToken cancellationToken)
        {
            var command = new UpdateUserPermissionsCommand(id, model.Permissions);

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpPut("{id:int}/password")]
        public async Task<IActionResult> PutPasswordAsync([FromRoute] int id, [FromBody] UpdateUserPasswordRequest model, CancellationToken cancellationToken)
        {
            var command = new UpdateUserPasswordCommand(id, model.NewPassword, Request.GetIfMatchHeader());

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] int id, CancellationToken cancellationToken)
        {
            var command = new DeleteUserCommand(id, Request.GetIfMatchHeader());

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
