using App.Core.ApplicationServices.Common.BankAccounts.Commands;
using App.Framework.AspNetCore;
using App.Presentation.Api.Area.Common.Models.BankAccounts;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Area.Common.Controllers.v1
{
    [Area("Common")]
    [Route("api/v1/common/bank-accounts")]
    public class BankAccountsController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateBankAccountRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateBankAccountCommand(request.Code, request.Title, request.BankName,
                request.BranchName, request.BranchCode, request.Type, request.AccountNumber, request.CardNumber,
                request.Iban, request.OwnerName, request.IsActive, request.OpeningBalance);

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutAsync([FromRoute] short id, [FromBody] UpdateBankAccountRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateBankAccountCommand(id, request.Code, request.Title, request.BankName, request.BranchName,
                request.BranchCode, request.Type, request.AccountNumber, request.CardNumber, request.Iban, request.OwnerName,
                request.IsActive, request.OpeningBalance, request.Version);

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] short id,
            CancellationToken cancellationToken)
        {
            var command = new DeleteBankAccountCommand(id);
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
