using App.Core.ApplicationServices.Common.BankAccounts;
using App.Core.Domain.Common.BankAccounts;
using App.Core.Domain.Events;
using App.Framework.AspNetCore;
using App.Presentation.Api.Area.Common.Models.BankAccounts;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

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
                request.Iban, request.OwnerName, request.IsActive);

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutAsync([FromRoute] short id, [FromBody] UpdateBankAccountRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateBankAccountCommand(id, request.Code, request.Title, request.BankName, request.BranchName,
                request.BranchCode, request.Type, request.AccountNumber, request.CardNumber, request.Iban, request.OwnerName,
                request.IsActive, request.Version);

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


    public class BankAccountCreatedHandler : IEntityCreatedHandler<BankAccount>
    {
        public async Task HandleAsync(EntityCreated<BankAccount> domainEvent, CancellationToken cancellationToken = default)
        {
            var bankAccount = domainEvent.Entity;
            var message = $"***** BankAccount Created: Id={bankAccount.Id}, Code={bankAccount.Code}, Title={bankAccount.Title}";
            Console.WriteLine(message);

            var json = JsonSerializer.Serialize(domainEvent, new JsonSerializerOptions { WriteIndented = true });
            Console.WriteLine("JSON:");
            Console.WriteLine(json);

            await Task.CompletedTask;
        }
    }

    public class BankAccountUpdatedHandler : IEntityUpdatedHandler<BankAccount>
    {
        public async Task HandleAsync(EntityUpdated<BankAccount> domainEvent, CancellationToken cancellationToken = default)
        {
            var bankAccount = domainEvent.Entity;
            var message = $"***** BankAccount Updated: Id={bankAccount.Id}, Code={bankAccount.Code}, Title={bankAccount.Title}";
            Console.WriteLine(message);

            var json = JsonSerializer.Serialize(domainEvent, new JsonSerializerOptions { WriteIndented = true });
            Console.WriteLine("JSON:");
            Console.WriteLine(json);

            await Task.CompletedTask;
        }
    }

    public class BankAccountDeletedHandler : IEntityDeletedHandler<BankAccount>
    {
        public async Task HandleAsync(EntityDeleted<BankAccount> domainEvent, CancellationToken cancellationToken = default)
        {
            var bankAccount = domainEvent.Entity;
            var message = $"***** BankAccount Deleted: Id={bankAccount.Id}, Code={bankAccount.Code}, Title={bankAccount.Title}";
            Console.WriteLine(message);

            var json = JsonSerializer.Serialize(domainEvent, new JsonSerializerOptions { WriteIndented = true });
            Console.WriteLine("JSON:");
            Console.WriteLine(json);

            await Task.CompletedTask;
        }
    }
}
