using App.Core.ApplicationsServices;
using App.Core.Domain.Treasury.Operations;
using App.Core.Domain.Treasury.PayableCheques;
using App.Core.Domain.Treasury.Payments;
using App.Core.Domain.Treasury.Reasons;
using App.Core.Domain.Treasury.ReceivableCheques;
using App.Core.DomainServices.Treasury;
using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Treasury.Payments.Commands
{
    public class CreatePaymentCommand : ICommand<long>
    {
        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public DateOnly Date { get; set; }
        public short ReasonId { get; set; }
        public int DetailedAccountId { get; set; }
        public string Description { get; set; }

        public List<CasheItem> CasheItems { get; set; } = [];
        public List<BankTransferItem> BankTransferItemItems { get; set; } = [];
        public List<ChequeItem> ChequeItems { get; set; } = [];
        public List<ChequeEndorsementItem> ChequeEndorsementItems { get; set; } = [];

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

        public class BankTransferItem 
        {
            public BankTransferItem(short operationId, int bankAccountId, DateOnly date, string referenceNumber, decimal amount, string description)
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

        public class ChequeItem
        {
            public ChequeItem(short operationId, short bankAccountId, string number, string serial, DateOnly dueDate, decimal amount, string description)
            {
                OperationId = operationId;
                BankAccountId = bankAccountId;
                Number = number;
                Serial = serial;
                DueDate = dueDate;
                Amount = amount;
                Description = description;
            }

            public short OperationId { get; set; }
            public short BankAccountId { get; set; }
            public string Number { get; set; }
            public string Serial { get; set; }
            public DateOnly DueDate { get; set; }
            public decimal Amount { get; set; }
            public string Description { get; set; }
        }

        public class ChequeEndorsementItem 
        {
            public ChequeEndorsementItem(short operationId, long receivableChequeId, string description)
            {
                OperationId = operationId;
                ReceivableChequeId = receivableChequeId;
                Description = description;
            }

            public short OperationId { get; set; }
            public long ReceivableChequeId { get; set; }
            public string Description { get; set; }
        }
    }

    public class CreatePaymentCommandHandler : ApplicationCommandHandler<CreatePaymentCommand, long>
    {
        private readonly IPaymentsRepository paymentsRepository;
        private readonly IPayableChequesRepository payableChequesRepository;
        private readonly IReceivableChequesRepository receivableChequesRepository;
        private readonly IReasonsService reasonsService;
        private readonly IOperationsService operationsService;

        public CreatePaymentCommandHandler(IPaymentsRepository paymentsRepository,
            IPayableChequesRepository payableChequesRepository,
            IReceivableChequesRepository receivableChequesRepository,
            IReasonsService reasonsService,
            IOperationsService operationsService)
        {
            this.paymentsRepository = paymentsRepository;
            this.payableChequesRepository = payableChequesRepository;
            this.receivableChequesRepository = receivableChequesRepository;
            this.reasonsService = reasonsService;
            this.operationsService = operationsService;
        }

        public override async Task<long> HandleAsync(CreatePaymentCommand command, CancellationToken cancellationToken = default)
        {
            var (reason, reasonAccount) = await reasonsService.ValidateAsync(command.ReasonId, command.DetailedAccountId);

            var id = await paymentsRepository.GenerateNextIdAsync(cancellationToken);
            var payment = new Payment(id, command.Number, command.SecondaryNumber, command.Date, FinancialPeriodId, reason.Id,
                reason.SubsidiaryAccountId, command.DetailedAccountId, command.Description);

            await AddCashesAsync(command, payment, cancellationToken);
            await AddBankTransfersAsync(command, payment, cancellationToken);
            await AddCheques(command, payment, cancellationToken);
            // TODO write needed code
            //await AddChequeEndorsements(command, payment, cancellationToken);

            payment.FinalizeCreation();

            await paymentsRepository.AddAsync(payment, cancellationToken);

            return id;
        }

        private Task AddChequeEndorsements(CreatePaymentCommand command, Payment payment, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
            //var index = 1;
            //foreach (var item in command.ChequeEndorsementItems)
            //{
            //    var receivableCheque = await receivableChequesRepository.GetAsync(item.ReceivableChequeId, cancellationToken);

            //    receivableCheque.IfNull()
            //        .Throw(BusinessException.Create($"چک خرج شده در ردیف {index} معتبر نیست."));

            //    receivableCheque.CanEndorse().IfFalse()
            //        .Throw(BusinessException.Create($"چک شماره {receivableCheque.Number} در وضعیتی نیست که بتوانید آنرا خرج کنید."));

            //    var (operation, account) = await operationsService.ValidateAsync(item.OperationId, receivableCheque.CashBoxId, cancellationToken);

            //    receivableCheque.Endorse();

            //    payment.AddChequeEndorsementItem(receivableCheque.Id, receivableCheque.Amount, item.Description);

            //    index++;
            //}
        }

        private async Task AddCheques(CreatePaymentCommand command, Payment payment, CancellationToken cancellationToken = default)
        {
            foreach (var item in command.ChequeItems)
            {
                var (operation, account) = await operationsService.ValidateAsync(item.OperationId, item.BankAccountId, cancellationToken);

                var payableChequeId = await payableChequesRepository.GenerateNextIdAsync(cancellationToken);
                var payableCheque = new PayableCheque(payableChequeId, payment.Id, payment.DetailedAccountId, item.BankAccountId, item.Number,
                    item.Serial, item.DueDate, item.Amount, item.Description);

                await payableChequesRepository.AddAsync(payableCheque, cancellationToken);

                payment.AddChequeItem(payableChequeId, operation.Id, operation.SubsidiaryAccountId, item.BankAccountId, item.Number,
                    item.Serial, item.DueDate, item.Amount, item.Description);
            }
        }

        private async Task AddBankTransfersAsync(CreatePaymentCommand command, Payment payment, CancellationToken cancellationToken = default)
        {
            foreach (var item in command.BankTransferItemItems)
            {
                var (operation, account) = await operationsService.ValidateAsync(item.OperationId, item.BankAccountId, cancellationToken);

                payment.AddBankTransferItem(operation.Id, operation.SubsidiaryAccountId, item.BankAccountId, item.Date, item.ReferenceNumber,
                    item.Amount, item.Description);
            }
        }

        private async Task AddCashesAsync(CreatePaymentCommand command, Payment payment, CancellationToken cancellationToken = default)
        {
            foreach (var item in command.CasheItems)
            {
                var (operation, account) = await operationsService.ValidateAsync(item.OperationId, item.CashBoxId, cancellationToken);

                payment.AddCashItem(operation.Id, operation.SubsidiaryAccountId, item.CashBoxId, item.Amount, item.Description);
            }
        }
    }
}