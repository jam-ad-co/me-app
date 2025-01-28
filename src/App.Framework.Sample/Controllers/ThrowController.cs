using App.Framework.Exceptions;
using App.Framework.Throw;
using App.Framework.Validation.Throw;
using Microsoft.AspNetCore.Mvc;
using App.Framework.Validation;

namespace App.Framework.Sample.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class ThrowController : ControllerBase 
    {
        [HttpGet]
        public IActionResult Throw([FromQuery] string message, CancellationToken cancellationToken) 
        {

            message.If(value =>
            {
                if (string.IsNullOrWhiteSpace(value))
                    return ValidationResult.Failure("مقدار وارد شده درست نیست");

                return ValidationResult.Success();
            }).Throw(validationResult => new UserFriendlyException(validationResult.FirstError().Message));

            return Ok("No Error");
        }
    }
}
