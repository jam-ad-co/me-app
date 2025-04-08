using App.Core.ApplicationServices.BankAccounts.Commands;
using App.Framework.AspNetCore;
using App.Presentation.Api.Controllers.Common.Models.BankAccounts;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Controllers.Common
{
    [Route("api/bank-accounts")]
    public class BankAccountsController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateBankAccountRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateBankAccountCommand(request.Code, request.Title, request.BankId, request.BranchName, request.BranchCode, request.Type, request.Number, request.CardNumber, request.Iban, request.OwnerName, request.IsActive);
            var bankAccountId = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(bankAccountId);
        }
    }
}
