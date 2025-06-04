using App.Core.ApplicationServices.Treasury.Payments.Commands;
using App.Framework.AspNetCore;
using App.Presentation.Api.Area.Treasury.V1.Models.Payments;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Area.Treasury.V1.Controllers
{
    [Area("Treasury")]
    [Route("api/v1/treasury/payments")]
    public class PaymentsController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreatePaymentRequest request, CancellationToken cancellationToken)
        {
            var command = new CreatePaymentCommand()
            {
                Number = request.Number,
                SecondaryNumber = request.SecondaryNumber,
                Date = request.Date,
                ReasonId = request.ReasonId,
                DetailedAccountId = request.DetailedAccountId,
                Description = request.Description,
                CasheItems = request.CasheItems
                    .Select(x => new CreatePaymentCommand.CasheItem(x.OperationId, x.CashBoxId, x.Amount, x.Description))
                    .ToList(),
                BankTransferItemItems = request.BankTransferItemItems
                    .Select(x => new CreatePaymentCommand.BankTransferItem(x.OperationId, x.BankAccountId, x.Date, x.ReferenceNumber, x.Amount, x.Description))
                    .ToList(),
                ChequeItems = request.ChequeItems
                    .Select(x => new CreatePaymentCommand.ChequeItem(x.OperationId, x.BankAccountId, x.Number, x.Serial, x.DueDate, x.Amount, x.Description))
                    .ToList(),
                ChequeEndorsementItems = request.ChequeEndorsementItems
                    .Select(x => new CreatePaymentCommand.ChequeEndorsementItem(x.OperationId, x.ReceivableChequeId, x.Description))
                    .ToList()
            };

            var result = await CommandPipeline.SendAsync(command, cancellationToken);
            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:long}")]
        public async Task<IActionResult> PutAsync([FromRoute] long id, [FromBody] UpdatePaymentRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdatePaymentCommand()
            {
                Id = id,
                Number = request.Number,
                SecondaryNumber = request.SecondaryNumber,
                Date = request.Date,
                ReasonId = request.ReasonId,
                DetailedAccountId = request.DetailedAccountId,
                Description = request.Description,
                Version = request.Version,
                CasheItems = request.CasheItems
                    .Select(x => new UpdatePaymentCommand.CasheItem(x.Id, x.OperationId, x.CashBoxId, x.Amount, x.Description, x.ChangeType))
                    .ToList(),
                BankTransferItemItems = request.BankTransferItemItems
                    .Select(x => new UpdatePaymentCommand.BankTransferItem(x.Id, x.OperationId, x.BankAccountId, x.Date, x.ReferenceNumber, x.Amount, x.Description, x.ChangeType))
                    .ToList(),
                ChequeItems = request.ChequeItems
                    .Select(x => new UpdatePaymentCommand.ChequeItem(x.Id, x.OperationId, x.BankAccountId, x.Number, x.Serial, x.DueDate, x.Amount, x.Description, x.ChangeType))
                    .ToList(),
                ChequeEndorsementItems = request.ChequeEndorsementItems
                    .Select(x => new UpdatePaymentCommand.ChequeEndorsementItem(x.Id, x.OperationId, x.ReceivableChequeId, x.Description, x.ChangeType))
                    .ToList()
            };

            await CommandPipeline.SendAsync(command, cancellationToken);
            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] long id, CancellationToken cancellationToken)
        {
            var command = new DeletePaymentCommand(id);
            await CommandPipeline.SendAsync(command, cancellationToken);
            return ApiResponse.NoContent();
        }
    }
}
