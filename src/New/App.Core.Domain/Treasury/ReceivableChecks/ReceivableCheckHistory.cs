using App.Framework.Domain.Entities;
using App.Shared.Domain.Entites;

namespace App.Core.Domain.Treasury.ReceivableChecks
{
    public class ReceivableCheckHistory : Entity<long>
    {
        private ReceivableCheckHistory()
        {
        }

        private ReceivableCheckHistory(long receivableCheckId, int nodeId, ReceivableCheckState state,
            DateOnly issueDate, ReferenceType referenceType, long referenceId)
        {
            ReceivableCheckId = receivableCheckId;
            NodeId = nodeId;
            State = state;
            IssueDate = issueDate;
            ReferenceType = referenceType;
            ReferenceId = referenceId;
        }

        public long ReceivableCheckId { get; private set; }
        public int NodeId { get; private set; }
        public ReceivableCheckState State { get; private set; }
        public DateOnly IssueDate { get; private set; }
        public ReferenceType ReferenceType { get; private set; }
        public long ReferenceId { get; private set; }

        public void Update(int nodeId, DateOnly issueDate)
        {
            NodeId = nodeId;
            IssueDate = issueDate;
        }

        public static ReceivableCheckHistory CreateForReceipt(long receivableCheckId, int nodeId,
            ReceivableCheckState state, DateOnly issueDate, long receiptId)
        {
            return new ReceivableCheckHistory(receivableCheckId, nodeId, state, issueDate, 
                ReferenceType.Receipt, receiptId);
        }

        public static ReceivableCheckHistory CreateForTransaction(long receivableCheckId, int nodeId,
            ReceivableCheckState state, DateOnly issueDate, long receivableCheckTransactionId)
        {
            return new ReceivableCheckHistory(receivableCheckId, nodeId, state, issueDate, 
                ReferenceType.ReceivableCheckTransaction, receivableCheckTransactionId);
        }
    }

}
