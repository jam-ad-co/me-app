using App.Core.Domain.Treasury.PayableCheckTransactions;
using App.Framework.Domain.Entities;
using App.Framework.Extensions.Enums;
using App.Shared.Domain;
using App.Shared.Domain.Entites;
using App.Shared.Domain.Exceptions;

namespace App.Core.Domain.Treasury.PayableChecks
{
    public interface IPayableCheckRepository : IRepository<PayableCheck, long>
    {
    }

    public  class PayableCheck : VersionableAuditableApplicationAggregateRoot<PayableCheck, long>
    {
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
            Status = PayableCheckStatus.Issued;
            Description = description;

            histories.Add(PayableCheckHistory.CreateForPayment(Status, issueDate, paymentId));

            RaiseCreatedEvent();
        }

        public string Number { get; private set; }
        public string SecondaryNumber { get; private set; }
        public string Serial { get; set; }
        public short BankAccountId { get; private set; }
        public int PartyId { get; private set; }
        public decimal Amount { get; private set; }
        public DateOnly DueDate { get; private set; }
        public DateOnly IssueDate { get; private set; }
        public PayableCheckStatus Status { get; private set; }
        public string Description { get; private set; }

        public IReadOnlyList<PayableCheckHistory> Histories => histories;

        public void Update()
        {
            //TODO: check variants

            RaiseUpdatedEvent();
        }

        public void Delete() 
        {
            //TODO: check variants

            RaiseDeletedEvent();
        }

        public PayableCheckTransaction Clear(long tansactionId, long number, string secondaryNumber,
            DateOnly issueDate, string description, short fiscalPeriodId) 
        {
            //TODO: Check invariants

            Status = PayableCheckStatus.Cleared;

            var transaction = new PayableCheckTransaction(tansactionId, number, secondaryNumber, BankAccountId,
                issueDate, description, fiscalPeriodId);

            histories.Add(PayableCheckHistory.CreateForTransaction(Status, issueDate, tansactionId));

            return transaction;
        }

        public PayableCheckTransaction Return(long tansactionId, long number, string secondaryNumber,
            DateOnly issueDate, string description, short fiscalPeriodId)
        {
            //TODO: Check invariants

            Status = PayableCheckStatus.Returned;

            var transaction = new PayableCheckTransaction(tansactionId, number, secondaryNumber, PartyId,
                issueDate, description, fiscalPeriodId);

            histories.Add(PayableCheckHistory.CreateForTransaction(Status, issueDate, tansactionId));

            return transaction;
        }

        public void DeleteTransaction(PayableCheckTransaction transaction)
        {
            //TODO: check invariant

            if (lastHistory == null
                || lastHistory.PayableCheckTransactionId != transaction.Id)
                throw new BusinessException("عملیات درخواستی مجاز نیست.");

            histories.Remove(lastHistory);
            transaction.Delete();
        }
    }

    public class PayableCheckHistory : Entity<long>
    {
        private PayableCheckHistory()
        {
        }

        private PayableCheckHistory(PayableCheckStatus status, DateOnly issueDate, 
            long? paymentId, long? payableCheckTransactionId)
        {
            Status = status;
            IssueDate = issueDate;
            PaymentId = paymentId;
            PayableCheckTransactionId = payableCheckTransactionId;
        }

        public long PayableCheckId { get; private set; }
        public PayableCheckStatus Status { get; private set; }
        public DateOnly IssueDate { get; private set; }
        public long? PaymentId { get; private set; }
        public long? PayableCheckTransactionId { get; private set; }

        public static PayableCheckHistory CreateForPayment(PayableCheckStatus status, DateOnly issueDate, long paymentId) 
        {
            return new(status, issueDate, paymentId, null);
        }

        public static PayableCheckHistory CreateForTransaction(PayableCheckStatus status, DateOnly issueDate, long payableCheckTransactionId)
        {
            return new(status, issueDate, null, payableCheckTransactionId);
        }
    }

    public enum PayableCheckStatus
    {
        [Title("پرداخت شده")]
        Issued = 1,

        [Title("وصول شده")]
        Cleared = 2,

        [Title("مسترد شده")]
        Returned = 3
    }
}
