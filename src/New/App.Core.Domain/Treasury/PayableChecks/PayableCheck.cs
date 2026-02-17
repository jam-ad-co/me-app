using App.Core.Domain.Treasury.PayableChecks.Statuses;
using App.Core.Domain.Treasury.PayableCheckTransactions;
using App.Shared.Domain.Entites;
using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Treasury.PayableChecks
{
    public  class PayableCheck : VersionableAuditableApplicationAggregateRoot<PayableCheck, long>
    {
        public const int NumberMaxLength = 64;
        public const int SecondaryNumberMaxLength = 64;
        public const int SerialMaxLength = 64;
        public const int DescriptionMaxLength = 1024;

        private List<PayableCheckHistory> histories = [];
        private PayableCheckHistory lastHistory => histories.OrderBy(x => x.Id).LastOrDefault();

        private PayableCheck()
        {
        }

        public PayableCheck(long id, string number, string secondaryNumber, string serial, short bankAccountId, 
            int partyId, decimal amount, DateOnly dueDate, DateOnly issueDate, string description, long paymentId)
        {
            Id = id;
            Number = number;
            SecondaryNumber = secondaryNumber;
            Serial = serial;
            BankAccountId = bankAccountId;
            PartyId = partyId;
            Amount = amount;
            DueDate = dueDate;
            IssueDate = issueDate;
            Status = Issued.Instance;
            Description = description;

            histories.Add(PayableCheckHistory.CreatePaymentHistory(Status, paymentId));

            RaiseCreatedEvent();
        }

        public string Number { get; private set; }
        public string SecondaryNumber { get; private set; }
        public string Serial { get; set; }
        public int BankAccountId { get; private set; }
        public int PartyId { get; private set; }
        public decimal Amount { get; private set; }
        public DateOnly DueDate { get; private set; }
        public DateOnly IssueDate { get; private set; }
        public PayableCheckStatus Status { get; private set; }
        public string Description { get; private set; }

        public IReadOnlyList<PayableCheckHistory> Histories => histories;

        public void Update()
        {
            if (!Status.CanUpdate())
                throw new BusinessException($"امکان ویرایش برای چک پرداختی شماره {Number} وجود ندارد.");

            RaiseUpdatedEvent();
        }

        public void Delete() 
        {
            if (!Status.CanDelete())
                throw new BusinessException($"امکان حذف برای چک پرداختی شماره {Number} وجود ندارد.");

            RaiseDeletedEvent();
        }

        public PayableCheckTransaction Clear(long tansactionId, long number, string secondaryNumber,
            DateOnly issueDate, string description, short fiscalPeriodId) 
        {
            if (!Status.CanClear())
                throw new BusinessException($"امکان وصول برای چک پرداختی شماره {Number} وجود ندارد.");

            Status = Cleared.Instance;

            var transaction = new PayableCheckTransaction(tansactionId, number, secondaryNumber, 
                PayableCheckTransactionType.Clear, Id, BankAccountId, issueDate, description, fiscalPeriodId);

            histories.Add(PayableCheckHistory.CreateTransactionHistory(Status, tansactionId));

            return transaction;
        }

        public PayableCheckTransaction Return(long tansactionId, long number, string secondaryNumber,
            DateOnly issueDate, string description, short fiscalPeriodId)
        {
            if (!Status.CanClear())
                throw new BusinessException($"امکان استرداد برای چک پرداختی شماره {Number} وجود ندارد.");

            Status = Returned.Instance;

            var transaction = new PayableCheckTransaction(tansactionId, number, secondaryNumber,
                PayableCheckTransactionType.Return, Id, PartyId, issueDate, description, fiscalPeriodId);

            histories.Add(PayableCheckHistory.CreateTransactionHistory(Status, tansactionId));

            return transaction;
        }

        public void DeleteTransaction(PayableCheckTransaction transaction)
        {
             if (lastHistory == null
                || lastHistory.PayableCheckTransactionId != transaction.Id)
                throw new BusinessException("امکان حذف تراکنش مورد نظر وجود ندارد. ابتدا آخرین تراکنش را حذف کنید.");

            histories.Remove(lastHistory);
            Status = lastHistory.Status;
            transaction.Delete();
        }
    }
}
