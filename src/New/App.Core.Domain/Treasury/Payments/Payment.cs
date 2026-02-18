using App.Core.Domain.Common.DetailAccounts;
using App.Core.Domain.Common.FiscalPeriods;
using App.Core.Domain.Treasury.PayableChecks;
using App.Core.Domain.Treasury.Payments.Types;
using App.Shared.Domain.Entites;
using App.Shared.Domain.Exceptions;
using App.Shared.Enums;

namespace App.Core.Domain.Treasury.Payments
{

    public class Payment : ProcessableAuditableAggregateRoot<Payment, long>, IHaveNumber
    {
        public const int SecondaryNumberMaxLength = 64;
        public const int DescriptionMaxLength = 1024;

        private List<PaymentCash> cashes = [];
        private List<PaymentBankTransfer> bankTransfers = [];
        private List<PaymentCheck> checks = [];

        private Payment()
        {
        }

        public Payment(long id, long number, string secondaryNumber, DetailAccount detailAccount, DateOnly issueDate, 
            PaymentType type, string description, IssuerSystem issuerSystem, short fiscalPeriodId)
        {
            type.EnsureDetailAccountAllows(detailAccount);

            // TODO: check fiscalperiod date and status

            Id = id;
            Number = number;
            SecondaryNumber = secondaryNumber;
            DetailAccountId = detailAccount.Id;
            IssueDate = issueDate;
            Type = type;
            Description = description;
            IssuerSystem = issuerSystem;
            FiscalPeriodId = fiscalPeriodId;

            RecalculateTotlaAmounts();
        }


        public long Number { get; private set; }
        public string SecondaryNumber { get; private set; }
        public int DetailAccountId { get; private set; }
        public DateOnly IssueDate { get; private set; }
        public decimal TotalAmount { get; private set; }
        public string Description { get; private set; }
        public IssuerSystem IssuerSystem { get; private set; }
        public short FiscalPeriodId { get; private set; }
        public PaymentType Type { get; private set; }
        public IReadOnlyList<PaymentCash> Cashes => cashes;
        public IReadOnlyList<PaymentBankTransfer> BankTransfers => bankTransfers;
        public IReadOnlyList<PaymentCheck> Checks => checks;

        public void Update(long number, string secondaryNumber, DetailAccount detailAccount, 
            DateOnly issueDate, string description, FiscalPeriod fiscalPeriod)
        {
            Type.EnsureDetailAccountAllows(detailAccount);

            Number = number;
            SecondaryNumber = secondaryNumber;
            DetailAccountId = detailAccount.Id;
            IssueDate = issueDate;
            Description = description;
            FiscalPeriodId = fiscalPeriod.Id;

            RecalculateTotlaAmounts();
        }

        public void Delete() 
        {
            if (Checks.Any())
                throw new BusinessException("چک ها هنوز حذف نشده است.");

            RaiseDeletedEvent();
        }

        public void AddCash(int cashDeskId, decimal amount, string description) 
        {
            if (!Type.CanHaveCash())
                throw new BusinessException($"امکان ثبت اقلام نقد برای پرداخت از نوع {Type.Title} وجود ندارد.");

            var cash = new PaymentCash(cashDeskId, amount, description);
            cashes.Add(cash);

            RecalculateTotlaAmounts();
        }

        public void UpdateCash(long lineId, int cashDeskId, decimal amount, string description)
        {
            var cash = cashes.FirstOrDefault(x => x.Id == lineId);
            if (cash == null)
                throw new BusinessException("پرداخت نقدی معتبر نیست.");

            cash.Update(cashDeskId, amount, description);

            RecalculateTotlaAmounts();
        }

        public void DeleteCash(long lineId)
        {
            var cash = cashes.FirstOrDefault(x => x.Id == lineId);
            if (cash == null)
                throw new BusinessException("پرداخت نقدی معتبر نیست.");

            cashes.Remove(cash);

            RecalculateTotlaAmounts();
        }

        public void AddBankTransfer(int bankAccountId, string referenceNumber,
            DateOnly issueDate, decimal amount, string description)
        {
            if (!Type.CanHaveBankTransfer())
                throw new BusinessException($"امکان ثبت حواله بانکی برای پرداخت از نوع {Type.Title} وجود ندارد.");

            var bankTransfer = new PaymentBankTransfer(bankAccountId, referenceNumber, issueDate, amount, description);
            bankTransfers.Add(bankTransfer);

            RecalculateTotlaAmounts();
        }

        public void UpdateBankTransfer(long lineId, int bankAccountId, string referenceNumber,
            DateOnly issueDate, decimal amount, string description)
        {
            var bankTransfer = bankTransfers.FirstOrDefault(x => x.Id == lineId);
            if (bankTransfer == null)
                throw new BusinessException("حواله بانکی معتبر نیست.");

            bankTransfer.Update(bankAccountId, referenceNumber, issueDate, amount, description);

            RecalculateTotlaAmounts();
        }

        public void DeleteBankTransfer(long lineId, int bankAccountId, string referenceNumber,
            DateOnly issueDate, decimal amount, string description)
        {
            var bankTransfer = bankTransfers.FirstOrDefault(x => x.Id == lineId);
            if (bankTransfer == null)
                throw new BusinessException("حواله بانکی معتبر نیست.");

            bankTransfers.Remove(bankTransfer);

            RecalculateTotlaAmounts();
        }

        public PayableCheck AddCheck(long payableCheckId, string number, string secondaryNumber, string serial, 
            short bankAccountId, decimal amount, DateOnly dueDate, string description) 
        {
            if (!Type.CanHaveCheck())
                throw new BusinessException($"امکان ثبت چک برای پرداخت از نوع {Type.Title} وجود ندارد.");

            var payableCheck = new PayableCheck(payableCheckId, number, secondaryNumber, serial, bankAccountId,
                DetailAccountId, amount, dueDate, IssueDate, description, Id);

            checks.Add(new(payableCheck));

            RecalculateTotlaAmounts();

            return payableCheck;
        }

        public void UpdateCheck(PayableCheck payableCheck)
        { 
            var check = checks.FirstOrDefault(x => x.PayableCheckId != payableCheck.Id);
            if (check == null)
                throw new BusinessException("چک ارسالی معتبر نیست.");

            check.Update(payableCheck);

            RecalculateTotlaAmounts();
        }

        public void DeleteCheck(PayableCheck payableCheck) 
        {
            var check = checks.FirstOrDefault(x => x.PayableCheckId == payableCheck.Id);
            if (check == null)
                throw new BusinessException("چک ارسالی معتبر نیست.");

            checks.Remove(check);

            RecalculateTotlaAmounts();
        }

        public void FinalizeCreation()
        {
            RaiseCreatedEvent();
        }

        public void FinalizeUpdate()
        {
            RaiseUpdatedEvent();
        }

        private void RecalculateTotlaAmounts()
        {
            var cashAmount = cashes.Sum(x => x.Amount);
            var bankTransferAmount = bankTransfers.Sum(x => x.Amount);
            var checkAmount = checks.Sum(x => x.Amount);
            TotalAmount = cashAmount + bankTransferAmount + checkAmount;
        }
    }
}
