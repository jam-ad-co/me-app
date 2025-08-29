using App.Core.ApplicationServices.Common.Parties.Commands;
using App.Framework.ApplicationServices;
using App.Framework.AspNetCore;
using App.Presentation.Api.Areas.Common.V1.Models.Parties;
using App.Shared.AspNetCore;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Areas.Common.V1.Controllers
{
    [Area("Common")]
    [Route("api/v1/common/parties")]
    public class PartiesController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreatePartyRequest model, CancellationToken cancellationToken)
        {
            var command = new CreatePartyCommand(model.DisplayName, model.Code, model.GroupId, model.Type,
                model.NationalIdentityCode, model.EconomicCode, model.IsActive, model.OpeningBalanceStatus, model.OpeningBalance);

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutAsync([FromRoute] int id, [FromBody] UpdatePartyRequest model, CancellationToken cancellationToken)
        {
            var command = new UpdatePartyCommand(id, model.DisplayName, model.Code, model.GroupId, model.Type,
                model.NationalIdentityCode, model.EconomicCode, model.IsActive, Request.GetIfMatchHeader());

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpPut("{id:int}/openings")]
        public async Task<IActionResult> PutOpeningBalanceAsync([FromRoute] int id, [FromBody] UpdatePartyOpeningBalanceRequest model, CancellationToken cancellationToken)
        {
            var command = new UpdatePartyOpeningBalanceCommand(id, model.OpeningBalanceStatus, model.OpeningBalance, Request.GetIfMatchHeader());

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] int id, CancellationToken cancellationToken)
        {
            var command = new DeletePartyCommand(id, Request.GetIfMatchHeader());

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
