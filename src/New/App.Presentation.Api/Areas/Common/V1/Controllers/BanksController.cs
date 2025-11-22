using App.Core.ApplicationServices.Common.Banks.Commands;
using App.Core.ApplicationServices.Common.Banks.Queries;
using App.Framework.ApplicationServices;
using App.Framework.AspNetCore;
using App.Presentation.Api.Areas.Common.V1.Models.Banks;
using App.Shared.AspNetCore;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Areas.Common.V1.Controllers
{
    [Area("Common")]
    [Route("api/v1/common/banks")]
    public class BanksController : ApplicationController
    {
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetAsync([FromRoute] short id, CancellationToken cancellationToken)
        {
            var command = new GetBankByIdQuery(id);
            var result = await QueryPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateOrUpdateBankModel model, CancellationToken cancellationToken)
        {
            var command = new CreateBankCommand(model.Title);
            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutAsync([FromRoute] short id, [FromBody] CreateOrUpdateBankModel model, CancellationToken cancellationToken)
        {
            var command = new UpdateBankCommand(id, model.Title, Request.GetIfMatchHeader());
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] short id, CancellationToken cancellationToken)
        {
            var command = new DeleteBankCommand(id, Request.GetIfMatchHeader());
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
