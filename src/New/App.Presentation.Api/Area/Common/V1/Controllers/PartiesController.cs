using App.Core.ApplicationServices.Common.Parties.Commands;
using App.Framework.ApplicationServices;
using App.Framework.AspNetCore;
using App.Presentation.Api.Area.Common.V1.Models.Parties;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Area.Common.V1.Controllers
{
    [Area("Common")]
    [Route("api/v1/common/parties")]
    public class PartiesController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreatePartyRequest request, CancellationToken cancellationToken)
        {
            var command = new CreatePartyCommand(request.DisplayName, request.Code, request.GroupId, request.Type,
                request.NationalIdentityCode, request.EconomicCode, request.IsActive, request.OpeningBalanceStatus, request.OpeningBalance);

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutAsync([FromRoute] int id, [FromBody] UpdatePartyRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdatePartyCommand(id, request.DisplayName, request.Code, request.GroupId, request.Type,
                request.NationalIdentityCode, request.EconomicCode, request.IsActive, request.Version);

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpPut("{id:int}/openings")]
        public async Task<IActionResult> PutOpeningBalanceAsync([FromRoute] int id, [FromBody] UpdatePartyOpeningBalanceRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdatePartyOpeningBalanceCommand(id, request.OpeningBalanceStatus, request.OpeningBalance, request.Version);

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] int id, CancellationToken cancellationToken)
        {
            var command = new DeletePartyCommand(id);
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
