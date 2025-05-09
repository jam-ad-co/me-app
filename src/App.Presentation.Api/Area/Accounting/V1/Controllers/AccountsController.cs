using App.Core.ApplicationServices.Accounting.Accounts.Command;
using App.Core.ApplicationServices.Accounting.Accounts.Queries;
using App.Core.Domain.Accounting.Accounts;
using App.Core.Domain.DTOs;
using App.Framework.AspNetCore;
using App.Framework.Extensions.Enums;
using App.Presentation.Api.Area.Accounting.V1.Models.Accounts;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Area.Accounting.V1.Controllers
{
    [Area("Accounting")]
    [Route("api/v1/accounting/accounts")]
    public class AccountsController : ApplicationController
    {
        [HttpPost("group")]
        public async Task<IActionResult> PostGroupAsync([FromBody] CreateGroupAccountRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateGroupAccountCommand(request.Code, request.Title, request.Type, request.CheckNormalBalance);
            var accountId = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(accountId);
        }

        [HttpPost("child")]
        public async Task<IActionResult> PostChildAsync([FromBody] CreateChildAccountRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateChildAccountCommand(request.ParentId, request.Code, request.Title, request.CheckNormalBalance);
            var accountId = await CommandPipeline.SendAsync(command, cancellationToken);
            return ApiResponse.Ok(accountId);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutAsync(short id, [FromBody] UpdateAccountRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateAccountCommand(id, request.Code, request.Title, request.CheckNormalBalance, request.Version);
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync(short id, CancellationToken cancellationToken)
        {
            var command = new DeleteAccountCommand(id);
            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetAsync([FromRoute] short id, CancellationToken cancellationToken)
        {
            var query = new GetAccountByIdQuery(id);
            var data = await QueryPipeline.SendAsync(query, cancellationToken);

            return ApiResponse.Ok(data);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync(CancellationToken cancellationToken)
        {
            var query = new GetAllAccountsQuery();
            var data = await QueryPipeline.SendAsync(query, cancellationToken);

            return ApiResponse.Ok(data);
        }

        [HttpGet("tree")]
        public async Task<IActionResult> GetTreeAsync(CancellationToken cancellationToken)
        {
            var query = new GetAccountsTreeQuery();
            var data = await QueryPipeline.SendAsync(query, cancellationToken);

            return ApiResponse.Ok(data);
        }

        [HttpGet("types")]
        public IActionResult GetAllTypes()
        {
            var data = Enum<AccountType>.ToList()
                .Select(x => x.ToEnumDto());

            return ApiResponse.Ok(data);
        }

        [HttpGet("levels")]
        public IActionResult GetAllLevels()
        {
            var data = Enum<AccountLevel>.ToList()
                .Select(x => x.ToEnumDto());

            return ApiResponse.Ok(data);
        }

        [HttpGet("normal-balances")]
        public IActionResult GetAllNormalBalance()
        {
            var data = Enum<AccountNormalBalance>.ToList()
                .Select(x => x.ToEnumDto());

            return ApiResponse.Ok(data);
        }
    }
}
