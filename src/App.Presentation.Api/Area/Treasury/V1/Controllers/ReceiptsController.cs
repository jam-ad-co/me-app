//using App.Core.ApplicationsServices;
//using App.Core.Domain.Common.TransactionHistories;
//using App.Core.Domain.Exceptions;
//using App.Core.Domain.Treasury.Receipts;
//using App.Core.Domain.Treasury.ReceivableCheques;
//using App.Framework.AspNetCore;
//using App.Framework.Domain.Uow;
//using App.Framework.Exceptions;
//using App.Framework.Validation.Throw;
//using App.Infrastructures.Persistence;
//using App.Infrastructures.Persistence.Extensions;
//using App.Presentation.Api.Area.Treasury.V1.Models.Receipts;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;

//namespace App.Presentation.Api.Area.Treasury.V1.Controllers
//{
//    [Area("Treasury")]
//    [Route("api/v1/treasury/receipts")]
//    public class ReceiptsController : ApplicationController
//    {
//        private readonly ApplicationDbContext context;
//        private readonly IUnitOfWork uow;
//        private readonly ApplicationRequestContext requestContext;

//        public ReceiptsController(ApplicationDbContext context,
//            IUnitOfWork uow,
//            ApplicationRequestContext requestContext)
//        {
//            this.context = context;
//            this.uow = uow;
//            this.requestContext = requestContext;
//        }

//        [HttpPost]
//        public async Task<IActionResult> PostAsync([FromBody] CreateReceiptRequest request, CancellationToken cancellationToken)
//        {
//            try
//            {
//                await uow.BeginTransactionAsync(cancellationToken);

//                var reason = await context.Reasons.FirstOrDefaultAsync(x => x.Id == request.ReasonId);
//                var reasonIsNotValid = reason is null || !reason.IsActive;
//                reasonIsNotValid.IfTrue().Throw(BadRequestException.Create("بابت انتخاب شده معتبر نیست."));

//                var id = await context.GenerateNextSequenceAsync<Receipt>(cancellationToken);
//                var receipt = new Receipt(id, request.Number, request.SecondaryNumber, request.Date, requestContext.FinancialPeriodId,
//                    reason.Id, reason.SubsidiaryAccountId, request.DetailedAccountId, request.Description);

//                foreach (var item in request.Cashes)
//                {
//                    var operation = await context.Operations.FirstOrDefaultAsync(x => x.Id == item.OperationId);
//                    var operationIsNotValid = operation is null || !operation.IsActive;
//                    operationIsNotValid.IfTrue().Throw(BadRequestException.Create("عملیات انتخاب شده معتبر نیست."));

//                    receipt.AddCashItem(operation.Id, operation.SubsidiaryAccountId, item.CashBoxId, item.Amount, item.Description);
//                }

//                foreach (var item in request.Banks)
//                {
//                    var operation = await context.Operations.FirstOrDefaultAsync(x => x.Id == item.OperationId);
//                    var operationIsNotValid = operation is null || !operation.IsActive;
//                    operationIsNotValid.IfTrue().Throw(BadRequestException.Create("عملیات انتخاب شده معتبر نیست."));

//                    receipt.AddBankItem(operation.Id, operation.SubsidiaryAccountId, item.BankAccountId, item.Date, item.ReferenceNumber, item.Amount, item.Description);
//                }

//                foreach (var item in request.Poses)
//                {
//                    var operation = await context.Operations.FirstOrDefaultAsync(x => x.Id == item.OperationId);
//                    var operationIsNotValid = operation is null || !operation.IsActive;
//                    operationIsNotValid.IfTrue().Throw(BadRequestException.Create("عملیات انتخاب شده معتبر نیست."));

//                    receipt.AddPosItem(operation.Id, operation.SubsidiaryAccountId, item.PosId, item.Date, item.ReferenceNumber, item.Amount, item.Description);
//                }

//                foreach (var item in request.Cheques)
//                {
//                    var operation = await context.Operations.FirstOrDefaultAsync(x => x.Id == item.OperationId);
//                    var operationIsNotValid = operation is null || !operation.IsActive;
//                    operationIsNotValid.IfTrue().Throw(BadRequestException.Create("عملیات انتخاب شده معتبر نیست."));

//                    var receivableChequeId = await context.GenerateNextSequenceAsync<ReceivableCheque>(cancellationToken);
//                    var receivableCheque = new ReceivableCheque(receivableChequeId, item.CashBoxId, receipt.DetailedAccountId, item.BankId,
//                        item.Number, item.Serial, item.SecondaryNumber, item.BranchTitle, item.BranchCode, item.AccountNumber, item.AccountOwner,
//                        item.DueDate, item.Amount, item.Description);

//                    await context.ReceivableCheques.AddAsync(receivableCheque, cancellationToken);

//                    receipt.AddChequeItem(receivableChequeId, item.CashBoxId, operation.Id, operation.SubsidiaryAccountId, item.BankId, item.Number,
//                        item.Serial, item.SecondaryNumber, item.BranchTitle, item.BranchCode, item.AccountNumber, item.AccountOwner,
//                        item.DueDate, item.Amount, item.Description);
//                }

//                receipt.FinalizeCreation();

//                await context.Receipts.AddAsync(receipt, cancellationToken);

//                await UpdateTransactionHistoryAsync(receipt, cancellationToken);

//                await context.SaveChangesAsync(cancellationToken);
//                await uow.CommitTransactionAsync(cancellationToken);
//                return ApiResponse.Ok(id);
//            }
//            catch (Exception)
//            {
//                await uow.RollbackTransactionAsync(cancellationToken);
//                throw;
//            }
//        }

//        [HttpPut("{id}")]
//        public async Task<IActionResult> PutAsync([FromRoute] long id, [FromBody] UpdateReceiptRequest request, CancellationToken cancellationToken)
//        {
//            try
//            {
//                await uow.BeginTransactionAsync(cancellationToken);

//                var receipt = await context.Receipts
//                    .Include(x => x.Cashes)
//                    .Include(x => x.Banks)
//                    .Include(X => X.Poses)
//                    .Include(x => x.Cheques)
//                    .FirstOrDefaultAsync(x => x.Id == id);

//                receipt.IfNull().Throw<NotFoundException>();

//                var reason = await context.Reasons.FirstOrDefaultAsync(x => x.Id == request.ReasonId);
//                var reasonIsNotValid = reason is null || !reason.IsActive;
//                reasonIsNotValid.IfTrue().Throw(BadRequestException.Create("بابت انتخاب شده معتبر نیست."));

//                receipt.Update(request.Number, request.SecondaryNumber, request.Date, reason.Id, reason.SubsidiaryAccountId,
//                    request.DetailedAccountId, request.Description);

//                foreach (var item in request.Cashes)
//                {
//                    var operation = await context.Operations.FirstOrDefaultAsync(x => x.Id == item.OperationId);
//                    var operationIsNotValid = operation is null || !operation.IsActive;
//                    operationIsNotValid.IfTrue().Throw(BadRequestException.Create("عملیات انتخاب شده معتبر نیست."));

//                    switch (item.ChangeType)
//                    {
//                        case Api.Models.ChangeType.Unchanged:
//                            break;

//                        case Api.Models.ChangeType.Added:
//                            receipt.AddCashItem(operation.Id, operation.SubsidiaryAccountId, item.CashBoxId, item.Amount, item.Description);
//                            break;

//                        case Api.Models.ChangeType.Updated:
//                            var updatedItem = receipt.Cashes.FirstOrDefault(x => x.Id == item.Id);
//                            receipt.UpdateCashItem(updatedItem, operation.Id, operation.SubsidiaryAccountId, item.CashBoxId, item.Amount, item.Description);
//                            break;

//                        case Api.Models.ChangeType.Deleted:
//                            var deletedItem = receipt.Cashes.FirstOrDefault(x => x.Id == item.Id);
//                            receipt.DeleteCashItem(deletedItem);
//                            break;
//                    }
//                }

//                foreach (var item in request.Banks)
//                {
//                    var operation = await context.Operations.FirstOrDefaultAsync(x => x.Id == item.OperationId);
//                    var operationIsNotValid = operation is null || !operation.IsActive;
//                    operationIsNotValid.IfTrue().Throw(BadRequestException.Create("عملیات انتخاب شده معتبر نیست."));

//                    switch (item.ChangeType)
//                    {
//                        case Api.Models.ChangeType.Unchanged:
//                            break;

//                        case Api.Models.ChangeType.Added:
//                            receipt.AddBankItem(operation.Id, operation.SubsidiaryAccountId, item.BankAccountId, item.Date, item.ReferenceNumber, item.Amount, item.Description);
//                            break;

//                        case Api.Models.ChangeType.Updated:
//                            var updatedItem = receipt.Banks.FirstOrDefault(x => x.Id == item.Id);
//                            receipt.UpdateBankItem(updatedItem, operation.Id, operation.SubsidiaryAccountId, item.BankAccountId, item.Date, item.ReferenceNumber, item.Amount, item.Description);
//                            break;

//                        case Api.Models.ChangeType.Deleted:
//                            var deletedItem = receipt.Banks.FirstOrDefault(x => x.Id == item.Id);
//                            receipt.DeleteBankItem(deletedItem);
//                            break;
//                    }
//                }

//                foreach (var item in request.Poses)
//                {
//                    var operation = await context.Operations.FirstOrDefaultAsync(x => x.Id == item.OperationId);
//                    var operationIsNotValid = operation is null || !operation.IsActive;
//                    operationIsNotValid.IfTrue().Throw(BadRequestException.Create("عملیات انتخاب شده معتبر نیست."));

//                    switch (item.ChangeType)
//                    {
//                        case Api.Models.ChangeType.Unchanged:
//                            break;

//                        case Api.Models.ChangeType.Added:
//                            receipt.AddPosItem(operation.Id, operation.SubsidiaryAccountId, item.PosId, item.Date, item.ReferenceNumber,
//                                item.Amount, item.Description);
//                            break;

//                        case Api.Models.ChangeType.Updated:
//                            var updatedItem = receipt.Poses.FirstOrDefault(x => x.Id == item.Id);
//                            receipt.UpdatePosItem(updatedItem, operation.Id, operation.SubsidiaryAccountId, item.PosId, item.Date,
//                                item.ReferenceNumber, item.Amount, item.Description);
//                            break;

//                        case Api.Models.ChangeType.Deleted:
//                            var deletedItem = receipt.Poses.FirstOrDefault(x => x.Id == item.Id);
//                            receipt.DeletePosItem(deletedItem);
//                            break;
//                    }
//                }

//                foreach (var item in request.Cheques)
//                {
//                    var operation = await context.Operations.FirstOrDefaultAsync(x => x.Id == item.OperationId);
//                    var operationIsNotValid = operation is null || !operation.IsActive;
//                    operationIsNotValid.IfTrue().Throw(BadRequestException.Create("عملیات انتخاب شده معتبر نیست."));

//                    switch (item.ChangeType)
//                    {
//                        case Api.Models.ChangeType.Unchanged:
//                            break;

//                        case Api.Models.ChangeType.Added:
//                            {
//                                var receivableChequeId = await context.GenerateNextSequenceAsync<ReceivableCheque>(cancellationToken);
//                                var receivableCheque = new ReceivableCheque(receivableChequeId, item.CashBoxId, receipt.DetailedAccountId, item.BankId,
//                                    item.Number, item.Serial, item.SecondaryNumber, item.BranchTitle, item.BranchCode, item.AccountNumber, item.AccountOwner,
//                                    item.DueDate, item.Amount, item.Description);

//                                await context.ReceivableCheques.AddAsync(receivableCheque, cancellationToken);

//                                receipt.AddChequeItem(0, item.CashBoxId, operation.Id, operation.SubsidiaryAccountId, item.BankId,
//                                    item.Number, item.Serial, item.SecondaryNumber, item.BranchTitle, item.BranchCode, item.AccountNumber,
//                                    item.AccountOwner, item.DueDate, item.Amount, item.Description);

//                                break;
//                            }

//                        case Api.Models.ChangeType.Updated:
//                            {
//                                var updatedItem = receipt.Cheques.FirstOrDefault(x => x.Id == item.Id);

//                                var receivableCheque = await context.ReceivableCheques.FirstOrDefaultAsync(x => x.Id == updatedItem.ReceivableChequeId, cancellationToken);

//                                if (receivableCheque == null)
//                                    throw BusinessException.Create($"چک {item.Number} پیدا نشد.");

//                                if(!receivableCheque.CanManipulate())
//                                    throw BusinessException.Create($"چک {item.Number} در وضعیتی نیست که بتوانید آنرا ویرایش کنید.");

//                                receivableCheque.Update(item.CashBoxId, receipt.DetailedAccountId, item.BankId, item.Number, item.Serial,
//                                    item.SecondaryNumber, item.BranchTitle, item.BranchCode, item.AccountNumber, item.AccountOwner, item.DueDate,
//                                    item.Amount, item.Description);

//                                receipt.UpdateChequeItem(updatedItem, item.CashBoxId, operation.Id, operation.SubsidiaryAccountId,
//                                    item.BankId, item.Number, item.Serial, item.SecondaryNumber, item.BranchTitle, item.BranchCode,
//                                    item.AccountNumber, item.AccountOwner, item.DueDate, item.Amount, item.Description);
//                                break;
//                            }

//                        case Api.Models.ChangeType.Deleted:
//                            var deletedItem = receipt.Cheques.FirstOrDefault(x => x.Id == item.Id);
//                            receipt.DeleteChequeItem(deletedItem);
//                            break;
//                    }
//                }

//                receipt.FinalizeUpdate();

//                context.Receipts.Update(receipt);

//                await UpdateTransactionHistoryAsync(receipt, cancellationToken);

//                await context.SaveChangesAsync(cancellationToken);
//                await uow.CommitTransactionAsync(cancellationToken);

//                return ApiResponse.Ok(id);
//            }
//            catch (Exception)
//            {
//                await uow.RollbackTransactionAsync(cancellationToken);
//                throw;
//            }
//        }

//        [HttpDelete("{id}")]
//        public async Task<IActionResult> DeleteAsync([FromRoute] long id, CancellationToken cancellationToken)
//        {
//            try
//            {
//                await uow.BeginTransactionAsync(cancellationToken);

//                var receipt = await context.Receipts
//                    .Include(x => x.Cashes)
//                    .Include(x => x.Banks)
//                    .Include(X => X.Poses)
//                    .Include(x => x.Cheques)
//                    .FirstOrDefaultAsync(x => x.Id == id);

//                receipt.IfNull().Throw<NotFoundException>();

//                foreach (var item in receipt.Cheques)
//                {
//                    var receivableCheque = await context.ReceivableCheques
//                        .FirstOrDefaultAsync(x => x.Id == item.ReceivableChequeId);

//                    if (!receivableCheque.CanManipulate())
//                        throw BusinessException.Create($"چک شماره {item.Number} در وضعیتی نیست که بتوانید آنرا حذف کنید.");

//                    receivableCheque.Delete();
//                    context.ReceivableCheques.Remove(receivableCheque);
//                }

//                receipt.Delete();
//                context.Receipts.Remove(receipt);

//                await context.TransactionHistories
//                    .RemoveRangeWhereAsync(x =>
//                        x.DocumentType == DocumentType.Receipt
//                        && x.DocumentId == receipt.Id);

//                await context.SaveChangesAsync(cancellationToken);
//                await uow.CommitTransactionAsync(cancellationToken);

//                return ApiResponse.Ok(id);
//            }
//            catch (Exception)
//            {
//                await uow.RollbackTransactionAsync(cancellationToken);
//                throw;
//            }
//        }

//        private async Task UpdateTransactionHistoryAsync(Receipt receipt, CancellationToken cancellationToken)
//        {
//            await context.TransactionHistories
//                .RemoveRangeWhereAsync(x =>
//                    x.DocumentType == DocumentType.Receipt
//                    && x.DocumentId == receipt.Id);

//            foreach (var item in receipt.Cashes)
//            {
//                var historyId = await context.GenerateNextSequenceAsync<TransactionHistory>(cancellationToken);

//                var history = new TransactionHistory(historyId, item.CashBoxId, DocumentType.Receipt, receipt.Id, receipt.Number,
//                    item.Description, receipt.Date, item.Amount, 0, receipt.FinancialPeriodId);

//                await context.TransactionHistories.AddAsync(history, cancellationToken);
//            }

//            foreach (var item in receipt.Banks)
//            {
//                var historyId = await context.GenerateNextSequenceAsync<TransactionHistory>(cancellationToken);

//                var history = new TransactionHistory(historyId, item.BankAccountId, DocumentType.Receipt, receipt.Id, receipt.Number,
//                    item.Description, receipt.Date, item.Amount, 0, receipt.FinancialPeriodId);

//                await context.TransactionHistories.AddAsync(history, cancellationToken);
//            }

//            foreach (var item in receipt.Poses)
//            {
//                var historyId = await context.GenerateNextSequenceAsync<TransactionHistory>(cancellationToken);

//                var history = new TransactionHistory(historyId, item.PosId, DocumentType.Receipt, receipt.Id, receipt.Number,
//                    item.Description, receipt.Date, item.Amount, 0, receipt.FinancialPeriodId);

//                await context.TransactionHistories.AddAsync(history, cancellationToken);
//            }

//            foreach (var item in receipt.Cheques)
//            {
//                var historyId = await context.GenerateNextSequenceAsync<TransactionHistory>(cancellationToken);

//                var history = new TransactionHistory(historyId, item.CashBoxId, DocumentType.Receipt, receipt.Id, receipt.Number,
//                    item.Description, receipt.Date, item.Amount, 0, receipt.FinancialPeriodId);

//                await context.TransactionHistories.AddAsync(history, cancellationToken);
//            }

//            var creditHistoryId = await context.GenerateNextSequenceAsync<TransactionHistory>(cancellationToken);

//            var creditHistory = new TransactionHistory(creditHistoryId, receipt.DetailedAccountId, DocumentType.Receipt, receipt.Id, receipt.Number,
//                receipt.Description, receipt.Date, 0, receipt.TotalAmount, receipt.FinancialPeriodId);

//            await context.TransactionHistories.AddAsync(creditHistory, cancellationToken);
//        }
//    }
//}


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
        private readonly ApplicationDbContext context;
        private readonly IUnitOfWork uow;
        private readonly ApplicationRequestContext requestContext;

        public ReceiptsController(ApplicationDbContext context,
            IUnitOfWork uow,
            ApplicationRequestContext requestContext)
        {
            this.context = context;
            this.uow = uow;
            this.requestContext = requestContext;
        }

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