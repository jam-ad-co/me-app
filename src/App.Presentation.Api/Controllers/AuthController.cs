using App.Core.ApplicationServices.Core.Identity.Commands;
using App.Framework.AspNetCore;
using App.Presentation.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Controllers
{
    [Route("api/v1/auth")]
    public class AuthController : ApplicationController
    {
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> LoginAsync([FromBody] LoginRequest request, CancellationToken cancellationToken)
        {
            var command = new LoginUserCommand(request.UserName, request.Password);

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request, CancellationToken cancellationToken)
        {
            var command = new RefreshTokenCommand(request.RefreshToken);

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }
    }
}
