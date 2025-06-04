using App.Core.ApplicationServices.Treasury.Receipts.Commands;
using App.Core.ApplicationsServices;
using App.Framework.AspNetCore;
using App.Framework.Domain.Uow;
using App.Infrastructures.Persistence;
using App.Presentation.Api.Area.Treasury.V1.Models.Receipts;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Area.Treasury.V1.Controllers
{
    [Area("Treasury")]
    [Route("api/v1/treasury/receipts")]
    public class ReceiptsController : ApplicationController
    {

        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateReceiptRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateReceiptCommand()
            {
                Number = request.Number,
                SecondaryNumber = request.SecondaryNumber,
                Date = request.Date,
                ReasonId = request.ReasonId,
                DetailedAccountId = request.DetailedAccountId,
                Description = request.Description,
                Cashes = request.Cashes
                     .Select(x => new CreateReceiptCommand.CasheItem(x.OperationId, x.CashBoxId, x.Amount, x.Description))
                     .ToList(),
                Banks = request.Banks
                     .Select(x => new CreateReceiptCommand.BankItem(x.OperationId, x.BankAccountId, x.Date, x.ReferenceNumber, x.Amount, x.Description))
                     .ToList(),
                Poses = request.Poses
                    .Select(x => new CreateReceiptCommand.PosItem(x.OperationId, x.PosId, x.Date, x.ReferenceNumber, x.Amount, x.Description))
                    .ToList(),
                Cheques = request.Cheques
                    .Select(x => new CreateReceiptCommand.ChequeItem(x.OperationId, x.CashBoxId, x.BankId, x.Number, x.Serial, x.SecondaryNumber,
                        x.BranchTitle, x.BranchCode, x.AccountNumber, x.AccountOwner, x.DueDate, x.Amount, x.Description))
                    .ToList()
            };

            var result = await CommandPipeline.SendAsync(command, cancellationToken);
            return ApiResponse.Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutAsync([FromRoute] long id, [FromBody] UpdateReceiptRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateReceiptCommand()
            {
                Id = id,
                Number = request.Number,
                SecondaryNumber = request.SecondaryNumber,
                Date = request.Date,
                ReasonId = request.ReasonId,
                DetailedAccountId = request.DetailedAccountId,
                Description = request.Description,
                Cashes = request.Cashes
                     .Select(x => new UpdateReceiptCommand.CasheItem(x.Id, x.OperationId, x.CashBoxId, x.Amount, x.Description, x.ChangeType))
                     .ToList(),
                Banks = request.Banks
                     .Select(x => new UpdateReceiptCommand.BankItem(x.Id, x.OperationId, x.BankAccountId, x.Date, x.ReferenceNumber, x.Amount, x.Description, x.ChangeType))
                     .ToList(),
                Poses = request.Poses
                    .Select(x => new UpdateReceiptCommand.PosItem(x.Id, x.OperationId, x.PosId, x.Date, x.ReferenceNumber, x.Amount, x.Description, x.ChangeType))
                    .ToList(),
                Cheques = request.Cheques
                    .Select(x => new UpdateReceiptCommand.ChequeItem(x.Id, x.OperationId, x.CashBoxId, x.BankId, x.Number, x.Serial, x.SecondaryNumber,
                        x.BranchTitle, x.BranchCode, x.AccountNumber, x.AccountOwner, x.DueDate, x.Amount, x.Description, x.ChangeType))
                    .ToList()
            };

            var result = await CommandPipeline.SendAsync(command, cancellationToken);
            return ApiResponse.NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] long id, CancellationToken cancellationToken)
        {
            var command = new DeleteReceiptCommand(id);

            var result = await CommandPipeline.SendAsync(command, cancellationToken);
            return ApiResponse.NoContent();
        }
    }
}