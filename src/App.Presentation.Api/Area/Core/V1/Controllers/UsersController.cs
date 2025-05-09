using App.Core.ApplicationServices.Core.Identity.Commands;
using App.Framework.AspNetCore;
using App.Presentation.Api.Area.Core.V1.Models;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Area.Core.V1.Controllers
{
    [Area("Core")]
    [Route("api/v1/core/users")]
    public class UsersController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateUserRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateUserCommand(request.UserName, request.DisplayName, request.Password, request.Email,
                request.EmailConfirmed, request.PhoneNumber, request.PhoneNumberConfirmed, request.IsActive);

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }
    }
}
