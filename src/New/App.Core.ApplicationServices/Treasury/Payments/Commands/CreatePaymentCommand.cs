using App.Core.Domain.Common.DetailAccounts;
using App.Core.Domain.Treasury.PayableChecks;
using App.Core.Domain.Treasury.Payments;
using App.Core.Domain.Treasury.Payments.Types;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Shared.ApplicationsServices;
using App.Shared.Enums;
using App.Shared.Extensions;

namespace App.Core.ApplicationServices.Treasury.Payments.Commands
{
    public class CreatePaymentCommand : ICommand<long>
    {
        public CreatePaymentCommand(long number, string secondaryNumber, int detailAccountId, 
            DateOnly issueDate, PaymentType type, string description, 
            List<Cash> cashes = null, List<BankTransfer> bankTransfers = null, List<Check> checks = null)
        {
            Number = number;
            SecondaryNumber = secondaryNumber;
            DetailAccountId = detailAccountId;
            IssueDate = issueDate;
            Type = type;
            Description = description;
            Cashes = cashes ?? [];
            BankTransfers = bankTransfers ?? [];
            Checks = checks ?? [];
        }

        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public int DetailAccountId { get; set; }
        public DateOnly IssueDate { get; set; }
        public PaymentType Type { get; set; }
        public string Description { get; set; }
        public List<Cash> Cashes { get; set; } = [];
        public List<BankTransfer> BankTransfers { get; set; } = [];
        public List<Check> Checks { get; set; } = [];

        public class Cash 
        {
            public Cash(int cashDeskId, decimal amount, string description)
            {
                CashDeskId = cashDeskId;
                Amount = amount;
                Description = description;
            }

            public int CashDeskId { get; set; }
            public decimal Amount { get; set; }
            public string Description { get; set; }
        }

        public class BankTransfer
        {
            public BankTransfer(int bankAccountId, string referenceNumber, DateOnly issueDate, decimal amount, string description)
            {
                BankAccountId = bankAccountId;
                ReferenceNumber = referenceNumber;
                IssueDate = issueDate;
                Amount = amount;
                Description = description;
            }

            public int BankAccountId { get; set; }
            public string ReferenceNumber { get; set; }
            public DateOnly IssueDate { get; set; }
            public decimal Amount { get; set; }
            public string Description { get; set; }
        }

        public class Check 
        {
            public Check(string number, string secondaryNumber, string serial,
                short bankAccountId, decimal amount, DateOnly dueDate, string description)
            {
                Number = number;
                SecondaryNumber = secondaryNumber;
                Serial = serial;
                BankAccountId = bankAccountId;
                Amount = amount;
                DueDate = dueDate;
                Description = description;
            }

            public string Number { get; set; }
            public string SecondaryNumber { get; set; }
            public string Serial { get; set; }
            public short BankAccountId { get; set; }
            public decimal Amount { get; set; }
            public DateOnly DueDate { get; set; }
            public string Description { get; set; }
        }
    }

    public class CreatePaymentCommandHandler : ApplicationCommandHandler<CreatePaymentCommand, long>
    {
        private readonly IPaymentRepository paymentRepository;
        private readonly IPayableCheckRepository payableCheckRepository;
        private readonly IDetailAccountRepository detailAccountRepository;

        public CreatePaymentCommandHandler(IPaymentRepository paymentRepository,
            IPayableCheckRepository payableCheckRepository,
            IDetailAccountRepository detailAccountRepository)
        {
            this.paymentRepository = paymentRepository;
            this.payableCheckRepository = payableCheckRepository;
            this.detailAccountRepository = detailAccountRepository;
        }

        public override async Task<long> HandleAsync(CreatePaymentCommand command, CancellationToken cancellationToken = default)
        {
            command.Number = await paymentRepository.ValidateOrGenerateNumber(FiscalPeriodId, command.Number, cancellationToken);

            var id = await paymentRepository.GenerateNextIdAsync(cancellationToken);
            var detailedAccount = await detailAccountRepository.FindDependencyOrThrowAsync(command.DetailAccountId, cancellationToken);

            var payment = new Payment(id, command.Number, command.SecondaryNumber, detailedAccount,
                command.IssueDate, command.Type, command.Description, IssuerSystem.Self, FiscalPeriodId);

            AddCashes(command, payment, cancellationToken);
            AddBankTransfers(command, payment, cancellationToken);
            await AddChecksAsync(command, payment, cancellationToken);

            await paymentRepository.AddAsync(payment, cancellationToken);

            return id;
        }

        private void AddCashes(CreatePaymentCommand command, Payment payment, CancellationToken cancellationToken)
        {
            foreach (var cash in command.Cashes)
                payment.AddCash(cash.CashDeskId, cash.Amount, cash.Description);
        }

        private void AddBankTransfers(CreatePaymentCommand command, Payment payment, CancellationToken cancellationToken)
        {
            foreach (var bankTransfer in command.BankTransfers)
                payment.AddBankTransfer(bankTransfer.BankAccountId, bankTransfer.ReferenceNumber,
                    bankTransfer.IssueDate, bankTransfer.Amount, bankTransfer.Description);
        }

        private async Task AddChecksAsync(CreatePaymentCommand command, Payment payment, CancellationToken cancellationToken)
        {
            foreach (var check in command.Checks)
            {
                var payableCheckId = await payableCheckRepository.GenerateNextIdAsync(cancellationToken);

                var payableCheck = payment.AddCheck(payableCheckId, check.Number, check.SecondaryNumber, check.Serial,
                    check.BankAccountId, check.Amount, check.DueDate, check.Description);

                await payableCheckRepository.AddAsync(payableCheck, cancellationToken);
            }
        }
    }
}
