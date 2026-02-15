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
        private List<PaymentCheck> checks = [];
        private int type;

        private Payment()
        {
        }

        public Payment(long id, long number, string secondaryNumber, DetailAccount detailAccount, DateOnly issueDate, 
            PaymentType type, string description, IssuerSystem issuerSystem, short fiscalPeriodId)
        {
            //if (!type.DetailAccountTypeAllows(detailAccount.Type))
            //    throw new BusinessException($"امکان ثبت حواله پرداخت از نوع {type.Title} برای طرف حساب از نوع {detailAccount.Type.Title()} وجود ندارد.");

            // TODO: check fiscalperiod date and status

            SetType(type);

            Id = id;
            Number = number;
            SecondaryNumber = secondaryNumber;
            //DetailAccountId = detailAccount.Id;
            DetailAccountId = 0;
            IssueDate = issueDate;
            Description = description;
            IssuerSystem = issuerSystem;
            FiscalPeriodId = fiscalPeriodId;

            TotalAmount = calculateTotalAmount();
        }


        public long Number { get; private set; }
        public string SecondaryNumber { get; private set; }
        public int DetailAccountId { get; private set; }
        public DateOnly IssueDate { get; private set; }
        public decimal TotalAmount { get; private set; }
        public string Description { get; private set; }
        public IssuerSystem IssuerSystem { get; private set; }
        public short FiscalPeriodId { get; private set; }

        public PaymentType Type => PaymentType.FromId(type);
        public IReadOnlyList<PaymentCheck> Checks => checks;

        public void Update(long number, string secondaryNumber, DetailAccount detailAccount, 
            DateOnly issueDate, string description, FiscalPeriod fiscalPeriod)
        {
            // TODO: check fiscalperiod date and status

            Number = number;
            SecondaryNumber = secondaryNumber;
            //DetailAccountId = detailAccount.Id;
            DetailAccountId = 0;
            IssueDate = issueDate;
            Description = description;
            FiscalPeriodId = fiscalPeriod.Id;

            TotalAmount = calculateTotalAmount();
        }

        public void Delete() 
        {
            RaiseDeletedEvent();
        }

        public PayableCheck AddCheck(long payableCheckId, string number, string secondaryNumber, string serial, 
            short bankAccountId, decimal amount, DateOnly dueDate, string description) 
        {
            // TODO: check variants

            var payableCheck = new PayableCheck(payableCheckId, number, secondaryNumber, serial, bankAccountId,
                DetailAccountId, amount, dueDate, IssueDate, description, Id);

            checks.Add(new(payableCheck));

            return payableCheck;
        }


        public void UpdateCheck(PayableCheck payableCheck)
        { 
            //TODO: check invariants

            var check = checks.FirstOrDefault(x => x.PayableCheckId != payableCheck.Id);
            if (check == null)
                throw new BusinessException("چک ارسالی معتبر نیست.");

            check.Update(payableCheck);
        }

        public void DeleteCheck(PayableCheck payableCheck) 
        {
            //TODO: check invariants

            var check = checks.FirstOrDefault(x => x.PayableCheckId != payableCheck.Id);
            if (check == null)
                throw new BusinessException("چک ارسالی معتبر نیست.");

            checks.Remove(check);
        }

        public void FinalizeCreation()
        {
            RaiseCreatedEvent();
        }

        public void FinalizeUpdate()
        {
            RaiseUpdatedEvent();
        }

        private decimal calculateTotalAmount()
        {
            var checkAmount = checks.Sum(x => x.Amount);
            return checkAmount;
        }

        private void SetType(PaymentType type) 
        {
            this.type = type.Id;
        }
    }
}
