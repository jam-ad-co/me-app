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

        private List<PaymentCheck> checks = [];
        //private int type;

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
        public IReadOnlyList<PaymentCheck> Checks => checks;

        public void Update(long number, string secondaryNumber, DetailAccount detailAccount, 
            DateOnly issueDate, string description, FiscalPeriod fiscalPeriod)
        {
            Type.EnsureDetailAccountAllows(detailAccount);

            // TODO: check fiscalperiod date and status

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

        public PayableCheck AddCheck(long payableCheckId, string number, string secondaryNumber, string serial, 
            short bankAccountId, decimal amount, DateOnly dueDate, string description) 
        {
            // TODO: check variants

            var payableCheck = new PayableCheck(payableCheckId, number, secondaryNumber, serial, bankAccountId,
                DetailAccountId, amount, dueDate, IssueDate, description, Id);

            checks.Add(new(payableCheck));

            RecalculateTotlaAmounts();

            return payableCheck;
        }


        public void UpdateCheck(PayableCheck payableCheck)
        { 
            //TODO: check invariants

            var check = checks.FirstOrDefault(x => x.PayableCheckId != payableCheck.Id);
            if (check == null)
                throw new BusinessException("چک ارسالی معتبر نیست.");

            check.Update(payableCheck);

            RecalculateTotlaAmounts();
        }

        public void DeleteCheck(PayableCheck payableCheck) 
        {
            //TODO: check invariants

            var check = Checks.FirstOrDefault(x => x.PayableCheckId == payableCheck.Id);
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
            var checkAmount = checks.Sum(x => x.Amount);
            TotalAmount = checkAmount;
        }
    }
}
