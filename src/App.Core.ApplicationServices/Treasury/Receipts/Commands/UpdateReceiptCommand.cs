using App.Core.ApplicationsServices;
using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Exceptions;
using App.Core.Domain.Treasury.Operations;
using App.Core.Domain.Treasury.Reasons;
using App.Core.Domain.Treasury.Receipts;
using App.Core.Domain.Treasury.ReceivableCheques;
using App.Core.Enums;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Treasury.Receipts.Commands
{
    public class UpdateReceiptCommand : ICommand
    {
        public long Id { get; set; }
        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public DateOnly Date { get; set; }
        public short ReasonId { get; set; }
        public int DetailedAccountId { get; set; }
        public string Description { get; set; }
        public List<CasheItem> Cashes { get; set; }
        public List<BankItem> Banks { get; set; }
        public List<PosItem> Poses { get; set; }
        public List<ChequeItem> Cheques { get; set; }
        public int Version { get; set; }

        public class CasheItem
        {
            public CasheItem(long id, short operationId, int cashBoxId, decimal amount, string description, ChangeType changeType)
            {
                Id = id;
                OperationId = operationId;
                CashBoxId = cashBoxId;
                Amount = amount;
                Description = description;
                ChangeType = changeType;
            }

            public long Id { get; set; }
            public short OperationId { get; set; }
            public int CashBoxId { get; set; }
            public decimal Amount { get; set; }
            public string Description { get; set; }
            public ChangeType ChangeType { get; set; }
        }

        public class BankItem
        {
            public BankItem(long id, short operationId, int bankAccountId, DateOnly date, string referenceNumber, decimal amount, 
                string description, ChangeType changeType)
            {
                Id = id;
                OperationId = operationId;
                BankAccountId = bankAccountId;
                Date = date;
                ReferenceNumber = referenceNumber;
                Amount = amount;
                Description = description;
                ChangeType = changeType;
            }

            public long Id { get; set; }
            public short OperationId { get; set; }
            public int BankAccountId { get; set; }
            public DateOnly Date { get; set; }
            public string ReferenceNumber { get; set; }
            public decimal Amount { get; set; }
            public string Description { get; set; }
            public ChangeType ChangeType { get; set; }
        }

        public class PosItem
        {
            public PosItem(long id, short operationId, int posId, DateOnly date, string referenceNumber, decimal amount, string description, ChangeType changeType)
            {
                Id = id;
                OperationId = operationId;
                PosId = posId;
                Date = date;
                ReferenceNumber = referenceNumber;
                Amount = amount;
                Description = description;
                ChangeType = changeType;
            }

            public long Id { get; set; }
            public short OperationId { get; set; }
            public int PosId { get; set; }
            public DateOnly Date { get; set; }
            public string ReferenceNumber { get; set; }
            public decimal Amount { get; set; }
            public string Description { get; set; }
            public ChangeType ChangeType { get; set; }
        }

        public class ChequeItem
        {
            public ChequeItem(long id, short operationId, int cashBoxId, short bankId, string number, string serial, string secondaryNumber, 
                string branchTitle, string branchCode, string accountNumber, string accountOwner, DateOnly dueDate, decimal amount, 
                string description, ChangeType changeType)
            {
                Id = id;
                OperationId = operationId;
                CashBoxId = cashBoxId;
                BankId = bankId;
                Number = number;
                Serial = serial;
                SecondaryNumber = secondaryNumber;
                BranchTitle = branchTitle;
                BranchCode = branchCode;
                AccountNumber = accountNumber;
                AccountOwner = accountOwner;
                DueDate = dueDate;
                Amount = amount;
                Description = description;
                ChangeType = changeType;
            }

            public long Id { get; set; }
            public short OperationId { get; set; }
            public int CashBoxId { get; set; }
            public short BankId { get; set; }
            public string Number { get; set; }
            public string Serial { get; set; }
            public string SecondaryNumber { get; set; }
            public string BranchTitle { get; set; }
            public string BranchCode { get; set; }
            public string AccountNumber { get; set; }
            public string AccountOwner { get; set; }
            public DateOnly DueDate { get; set; }
            public decimal Amount { get; set; }
            public string Description { get; set; }
            public ChangeType ChangeType { get; set; }
        }
    }

    public class UpdateReceiptRequestHandler : ApplicationCommandHandler<UpdateReceiptCommand>
    {
        private readonly IOperationsRepository operationsRepository;
        private readonly IReasonsRepository reasonsRepository;
        private readonly IReceiptsRepository receiptsRepository;
        private readonly IDetailedAccountsRepository detailedAccountsRepository;
        private readonly IReceivableChequesRepository receivableChequesRepository;

        public UpdateReceiptRequestHandler(IOperationsRepository operationsRepository,
            IReasonsRepository reasonsRepository,
            IReceiptsRepository receiptsRepository,
            IDetailedAccountsRepository detailedAccountsRepository,
            IReceivableChequesRepository receivableChequesRepository)
        {
            this.operationsRepository = operationsRepository;
            this.reasonsRepository = reasonsRepository;
            this.receiptsRepository = receiptsRepository;
            this.detailedAccountsRepository = detailedAccountsRepository;
            this.receivableChequesRepository = receivableChequesRepository;
        }

        public override async Task HandleAsync(UpdateReceiptCommand command, CancellationToken cancellationToken = default)
        {
            var receipt = await receiptsRepository.GetAsync(command.Id, cancellationToken);

            receipt.IfNull().Throw<NotFoundException>();

            receipt.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            var (reason, reasonAccount) = await ValidateReason(command.ReasonId, command.DetailedAccountId);

            receipt.Update(command.Number, command.SecondaryNumber, command.Date, reason.Id, reason.SubsidiaryAccountId,
                command.DetailedAccountId, command.Description);

            await UpdateCashesAsync(command, receipt, cancellationToken);

            await UpdateBanksAsync(command, receipt, cancellationToken);

            await UpdatePosesAsync(command, receipt, cancellationToken);

            await UpdateChequesAsync(command, receipt, cancellationToken);

            receipt.FinalizeUpdate();

            await receiptsRepository.UpdateAsync(receipt, cancellationToken);
        }

        private async Task UpdateChequesAsync(UpdateReceiptCommand command, Receipt receipt, CancellationToken cancellationToken = default)
        {
            foreach (var item in command.Cheques)
            {
                var (operation, account) = await ValidateOperation(item.OperationId, item.CashBoxId);

                switch (item.ChangeType)
                {
                    case ChangeType.Added:
                        {
                            var receivableChequeId = await receivableChequesRepository.GenerateNextIdAsync(cancellationToken);

                            var receivableCheque = new ReceivableCheque(receivableChequeId, item.CashBoxId, receipt.DetailedAccountId, item.BankId,
                                item.Number, item.Serial, item.SecondaryNumber, item.BranchTitle, item.BranchCode, item.AccountNumber, item.AccountOwner,
                                item.DueDate, item.Amount, item.Description);

                            await receivableChequesRepository.AddAsync(receivableCheque, cancellationToken);

                            receipt.AddChequeItem(0, item.CashBoxId, operation.Id, operation.SubsidiaryAccountId, item.BankId,
                                item.Number, item.Serial, item.SecondaryNumber, item.BranchTitle, item.BranchCode, item.AccountNumber,
                                item.AccountOwner, item.DueDate, item.Amount, item.Description);

                            break;
                        }

                    case ChangeType.Updated:
                        {
                            var updatedItem = receipt.Cheques.FirstOrDefault(x => x.Id == item.Id);

                            var receivableCheque = await receivableChequesRepository.GetAsync(updatedItem.ReceivableChequeId, cancellationToken);

                            receivableCheque.IfNull()
                                .Throw(BusinessException.Create($"چک {item.Number} پیدا نشد."));

                            receivableCheque.CanManipulate().IfFalse()
                                .Throw(BusinessException.Create($"چک {item.Number} در وضعیتی نیست که بتوانید آنرا ویرایش کنید."));

                            receivableCheque.Update(item.CashBoxId, receipt.DetailedAccountId, item.BankId, item.Number, item.Serial,
                                item.SecondaryNumber, item.BranchTitle, item.BranchCode, item.AccountNumber, item.AccountOwner, item.DueDate,
                                item.Amount, item.Description);

                            await receivableChequesRepository.UpdateAsync(receivableCheque, cancellationToken);

                            receipt.UpdateChequeItem(updatedItem, item.CashBoxId, operation.Id, operation.SubsidiaryAccountId,
                                item.BankId, item.Number, item.Serial, item.SecondaryNumber, item.BranchTitle, item.BranchCode,
                                item.AccountNumber, item.AccountOwner, item.DueDate, item.Amount, item.Description);

                            break;
                        }

                    case ChangeType.Deleted:
                        {
                            var deletedItem = receipt.Cheques.FirstOrDefault(x => x.Id == item.Id);

                            var receivableCheque = await receivableChequesRepository.GetAsync(deletedItem.ReceivableChequeId, cancellationToken);

                            receivableCheque.IfNull()
                                .Throw(BusinessException.Create($"چک {item.Number} پیدا نشد."));

                            receivableCheque.CanManipulate().IfFalse()
                                .Throw(BusinessException.Create($"چک {item.Number} در وضعیتی نیست که بتوانید آنرا حذف کنید."));

                            receivableCheque.Delete();
                            await receivableChequesRepository.RemoveAsync(receivableCheque, cancellationToken);

                            receipt.DeleteChequeItem(deletedItem);

                            break;
                        }
                }
            }
        }

        private async Task UpdatePosesAsync(UpdateReceiptCommand command, Receipt receipt, CancellationToken cancellationToken = default)
        {
            foreach (var item in command.Poses)
            {
                var (operation, account) = await ValidateOperation(item.OperationId, item.PosId);

                switch (item.ChangeType)
                {
                    case ChangeType.Unchanged:
                        break;

                    case ChangeType.Added:
                        receipt.AddPosItem(operation.Id, operation.SubsidiaryAccountId, item.PosId, item.Date, item.ReferenceNumber,
                            item.Amount, item.Description);
                        break;

                    case ChangeType.Updated:
                        var updatedItem = receipt.Poses.FirstOrDefault(x => x.Id == item.Id);
                        receipt.UpdatePosItem(updatedItem, operation.Id, operation.SubsidiaryAccountId, item.PosId, item.Date,
                            item.ReferenceNumber, item.Amount, item.Description);
                        break;

                    case ChangeType.Deleted:
                        var deletedItem = receipt.Poses.FirstOrDefault(x => x.Id == item.Id);
                        receipt.DeletePosItem(deletedItem);
                        break;
                }
            }
        }

        private async Task UpdateBanksAsync(UpdateReceiptCommand command, Receipt receipt, CancellationToken cancellationToken = default)
        {
            foreach (var item in command.Banks)
            {
                var (operation, account) = await ValidateOperation(item.OperationId, item.BankAccountId);

                switch (item.ChangeType)
                {
                    case ChangeType.Unchanged:
                        break;

                    case ChangeType.Added:
                        receipt.AddBankItem(operation.Id, operation.SubsidiaryAccountId, item.BankAccountId, item.Date, item.ReferenceNumber,
                            item.Amount, item.Description);
                        break;

                    case ChangeType.Updated:
                        var updatedItem = receipt.Banks.FirstOrDefault(x => x.Id == item.Id);
                        receipt.UpdateBankItem(updatedItem, operation.Id, operation.SubsidiaryAccountId, item.BankAccountId, item.Date,
                            item.ReferenceNumber, item.Amount, item.Description);
                        break;

                    case ChangeType.Deleted:
                        var deletedItem = receipt.Banks.FirstOrDefault(x => x.Id == item.Id);
                        receipt.DeleteBankItem(deletedItem);
                        break;
                }
            }
        }

        private async Task UpdateCashesAsync(UpdateReceiptCommand command, Receipt receipt, CancellationToken cancellationToken = default)
        {
            foreach (var item in command.Cashes)
            {
                var (operation, account) = await ValidateOperation(item.OperationId, item.CashBoxId);
                switch (item.ChangeType)
                {
                    case ChangeType.Unchanged:
                        break;

                    case ChangeType.Added:
                        receipt.AddCashItem(operation.Id, operation.SubsidiaryAccountId, item.CashBoxId, item.Amount, item.Description);
                        break;

                    case ChangeType.Updated:
                        var updatedItem = receipt.Cashes.FirstOrDefault(x => x.Id == item.Id);
                        receipt.UpdateCashItem(updatedItem, operation.Id, operation.SubsidiaryAccountId, item.CashBoxId, item.Amount, item.Description);
                        break;

                    case ChangeType.Deleted:
                        var deletedItem = receipt.Cashes.FirstOrDefault(x => x.Id == item.Id);
                        receipt.DeleteCashItem(deletedItem);
                        break;
                }
            }
        }

        private async Task<(Reason, DetailedAccount)> ValidateReason(short reasonId, int detailedAccountId, CancellationToken cancellationToken = default)
        {
            var reason = await reasonsRepository.GetAsync(reasonId, cancellationToken);
            (reason is null || !reason.IsActive).IfTrue()
                .Throw(BusinessException.Create("بابت انتخاب شده معتبر نیست."));

            var account = await detailedAccountsRepository.GetAsync(detailedAccountId, cancellationToken);
            (account is null || reason.DetailedAccountType != account.Type).IfTrue()
                .Throw(BusinessException.Create("حسابی که برای بابت انتخاب شده معتبر نیست."));

            return (reason, account);
        }

        private async Task<(Operation, DetailedAccount)> ValidateOperation(short operationId, int detailedAccountId, CancellationToken cancellationToken = default)
        {
            var operation = await operationsRepository.GetAsync(operationId, cancellationToken);
            (operation is null || !operation.IsActive).IfTrue()
                .Throw(BusinessException.Create("عملیات انتخاب شده معتبر نیست."));

            var account = await detailedAccountsRepository.GetAsync(detailedAccountId, cancellationToken);
            (account is null || operation.DetailedAccountType != account.Type).IfTrue()
                .Throw(BusinessException.Create("حسابی که برای عملیات انتخاب شده معتبر نیست."));

            return (operation, account);
        }
    }
}
