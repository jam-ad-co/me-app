using App.Core.ApplicationsServices;
using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Exceptions;
using App.Core.Domain.Treasury.Operations;
using App.Core.Domain.Treasury.Reasons;
using App.Core.Domain.Treasury.Receipts;
using App.Core.Domain.Treasury.ReceivableCheques;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Treasury.Receipts.Commands
{
    public class CreateReceiptCommand : ICommand<long>
    {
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

        public class CasheItem
        {
            public CasheItem(short operationId, int cashBoxId, decimal amount, string description)
            {
                OperationId = operationId;
                CashBoxId = cashBoxId;
                Amount = amount;
                Description = description;
            }

            public short OperationId { get; set; }
            public int CashBoxId { get; set; }
            public decimal Amount { get; set; }
            public string Description { get; set; }
        }

        public class BankItem
        {
            public BankItem(short operationId, int bankAccountId, DateOnly date, string referenceNumber, decimal amount, string description)
            {
                OperationId = operationId;
                BankAccountId = bankAccountId;
                Date = date;
                ReferenceNumber = referenceNumber;
                Amount = amount;
                Description = description;
            }

            public short OperationId { get; set; }
            public int BankAccountId { get; set; }
            public DateOnly Date { get; set; }
            public string ReferenceNumber { get; set; }
            public decimal Amount { get; set; }
            public string Description { get; set; }
        }

        public class PosItem
        {
            public PosItem(short operationId, int posId, DateOnly date, string referenceNumber, decimal amount, string description)
            {
                OperationId = operationId;
                PosId = posId;
                Date = date;
                ReferenceNumber = referenceNumber;
                Amount = amount;
                Description = description;
            }

            public short OperationId { get; set; }
            public int PosId { get; set; }
            public DateOnly Date { get; set; }
            public string ReferenceNumber { get; set; }
            public decimal Amount { get; set; }
            public string Description { get; set; }
        }

        public class ChequeItem
        {
            public ChequeItem(short operationId, int cashBoxId, short bankId, string number, string serial, string secondaryNumber, string branchTitle, 
                string branchCode, string accountNumber, string accountOwner, DateOnly dueDate, decimal amount, string description)
            {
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
            }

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
        }
    }

    public class CreateReceiptCommandHandler : ApplicationCommandHandler<CreateReceiptCommand, long>
    {
        private readonly IOperationsRepository operationsRepository;
        private readonly IReasonsRepository reasonsRepository;
        private readonly IReceiptsRepository receiptsRepository;
        private readonly IDetailedAccountsRepository detailedAccountsRepository;
        private readonly IReceivableChequesRepository receivableChequesRepository;

        public CreateReceiptCommandHandler(IOperationsRepository operationsRepository,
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

        public override async Task<long> HandleAsync(CreateReceiptCommand command, CancellationToken cancellationToken = default)
        {
            var (reason, reasonAccount) = await ValidateReason(command.ReasonId, command.DetailedAccountId);

            var id = await receiptsRepository.GenerateNextIdAsync(cancellationToken);
            var receipt = new Receipt(id, command.Number, command.SecondaryNumber, command.Date, FinancialPeriodId,
                reason.Id, reason.SubsidiaryAccountId, command.DetailedAccountId, command.Description);

            await AddCashesAsync(command, receipt);

            await AddBanksAsync(command, receipt);

            await AddPosesAsync(command, receipt);

            await AddChequesAsync(command, receipt, cancellationToken);

            receipt.FinalizeCreation();

            await receiptsRepository.AddAsync(receipt);

            return id;
        }

        private async Task AddChequesAsync(CreateReceiptCommand command, Receipt receipt, CancellationToken cancellationToken)
        {
            foreach (var item in command.Cheques)
            {
                var (operation, account) = await ValidateOperation(item.OperationId, item.CashBoxId);

                var receivableChequeId = await receivableChequesRepository.GenerateNextIdAsync(cancellationToken);
                var receivableCheque = new ReceivableCheque(receivableChequeId, item.CashBoxId, receipt.DetailedAccountId, item.BankId,
                    item.Number, item.Serial, item.SecondaryNumber, item.BranchTitle, item.BranchCode, item.AccountNumber, item.AccountOwner,
                    item.DueDate, item.Amount, item.Description);

                await receivableChequesRepository.AddAsync(receivableCheque, cancellationToken);

                receipt.AddChequeItem(receivableChequeId, item.CashBoxId, operation.Id, operation.SubsidiaryAccountId, item.BankId,
                    item.Number, item.Serial, item.SecondaryNumber, item.BranchTitle, item.BranchCode, item.AccountNumber, item.AccountOwner,
                    item.DueDate, item.Amount, item.Description);
            }
        }

        private async Task AddPosesAsync(CreateReceiptCommand command, Receipt receipt)
        {
            foreach (var item in command.Poses)
            {
                var (operation, account) = await ValidateOperation(item.OperationId, item.PosId);
                receipt.AddPosItem(operation.Id, operation.SubsidiaryAccountId, item.PosId, item.Date, item.ReferenceNumber,
                    item.Amount, item.Description);
            }
        }

        private async Task AddBanksAsync(CreateReceiptCommand command, Receipt receipt)
        {
            foreach (var item in command.Banks)
            {
                var (operation, account) = await ValidateOperation(item.OperationId, item.BankAccountId);
                receipt.AddBankItem(operation.Id, operation.SubsidiaryAccountId, item.BankAccountId, item.Date, item.ReferenceNumber,
                    item.Amount, item.Description);
            }
        }

        private async Task AddCashesAsync(CreateReceiptCommand command, Receipt receipt)
        {
            foreach (var item in command.Cashes)
            {
                var (operation, account) = await ValidateOperation(item.OperationId, item.CashBoxId);
                receipt.AddCashItem(operation.Id, operation.SubsidiaryAccountId, item.CashBoxId, item.Amount, item.Description);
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
