using App.Core.ApplicationServices.Common.Banks;
using App.Framework.AspNetCore;
using App.Presentation.Api.Area.Common.V1.Models.Banks;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Area.Common.V1.Controllers
{
    [Area("Common")]
    [Route("api/v1/common/banks")]
    public class BanksController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateBankRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateBankCommand(
                request.Code, request.Title, request.BankName, request.BranchName, request.BranchCode,
                request.Type, request.AccountNumber, request.CardNumber, request.Iban,
                request.OwnerName, request.IsActive, request.OpeningBalance, request.OpeningDate);

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutAsync([FromRoute] short id, [FromBody] UpdateBankRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateBankCommand(
                id, request.Code, request.Title, request.BankName, request.BranchName, request.BranchCode,
                request.Type, request.AccountNumber, request.CardNumber, request.Iban,
                request.OwnerName, request.IsActive, request.Version);

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] short id, CancellationToken cancellationToken)
        {
            var command = new DeleteBankCommand(id);
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
