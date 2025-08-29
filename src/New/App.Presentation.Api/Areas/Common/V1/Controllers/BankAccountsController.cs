using App.Core.ApplicationServices.Common.BankAccounts.Commands;
using App.Framework.AspNetCore;
using App.Presentation.Api.Areas.Common.V1.Models.BankAccounts;
using App.Shared.AspNetCore;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Areas.Common.V1.Controllers
{
    [Area("Common")]
    [Route("api/v1/common/bank-accounts")]
    public class BankAccountsController : ApplicationController 
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateBankAccountRequest model, CancellationToken cancellationToken)
        {
            var command = new CreateBankAccountCommand(model.Code, model.Title, model.BankId, model.BranchName, model.BranchCode, 
                model.Type, model.AccountNumber, model.CardNumber, model.Iban, model.OwnerName, model.IsActive, model.OpeningBalance);

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutAsync([FromRoute] int id, [FromBody] UpdateBankAccountRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateBankAccountCommand(id, request.Code, request.Title, request.BankId, request.BranchName, request.BranchCode,
                request.Type, request.AccountNumber, request.CardNumber, request.Iban, request.OwnerName, request.IsActive, Request.GetIfMatchHeader());

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpPut("{id:int}/openings")]
        public async Task<IActionResult> PutOpningBalanceAsync([FromRoute] int id, [FromBody] UpdateBankAccountOpeningBalanceRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateBankAccountOpeningBalanceCommand(id, request.OpeningBalance, Request.GetIfMatchHeader());

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] int id, CancellationToken cancellationToken)
        {
            var command = new DeleteBankAccountCommand(id, Request.GetIfMatchHeader());

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
