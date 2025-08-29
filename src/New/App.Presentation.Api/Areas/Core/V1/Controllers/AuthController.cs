using App.Core.ApplicationServices.Core.Identity.Commands;
using App.Framework.AspNetCore;
using App.Presentation.Api.Areas.Core.V1.Models.Identity;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Areas.Core.V1.Controllers
{

    [Area("Core")]
    [Route("api/v1/core/auth")]
    public class AuthController : ApplicationController
    {
        [HttpPost("login")]
        public async Task<IActionResult> LoginAsync([FromBody] LoginRequest request, CancellationToken cancellationToken)
        {
            var command = new LoginByUserNameCommand(request.UserName, request.Password);

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request, CancellationToken cancellationToken)
        {
            var command = new LoginByRefreshTokenCommand(request.RefreshToken);

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }
    }
}
