using App.Core.ApplicationServices.Banks.Create;
using App.Core.ApplicationServices.Banks.Update;
using App.Framework.ApplicationServices;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Controllers.Common
{
    [ApiController]
    [Route("api/banks")]
    public class BanksController : ControllerBase
    {
        private readonly CommandPipeline commandPipeline;

        public BanksController(CommandPipeline commandPipeline)
        {
            this.commandPipeline = commandPipeline;
        }

        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateBankCommand model, CancellationToken cancellationToken) 
        {
            var result = await commandPipeline.SendAsync(model, cancellationToken);
            return Ok(new
            {
                Id = result
            });
        }

        [HttpPut]
        public async Task<IActionResult> PostAsync([FromBody] UpdateBankCommand model, CancellationToken cancellationToken)
        {
            var result = await commandPipeline.SendAsync(model, cancellationToken);
            return NoContent();
        }
    }
}
