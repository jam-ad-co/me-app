using App.Core.Domain.Entites;
using App.Framework.Domain.Entities;

namespace App.Core.Domain.Treasury.ReceivableChequeBankings
{
    public class ReceivableChequeBanking : AuditableVersionedApplicationAggregateRoot<ReceivableChequeBanking, long>
    {
        private List<ReceivableChequeBankingItem> items = [];

        private ReceivableChequeBanking()
        {
        }

        public ReceivableChequeBanking(long number, string secondaryNumber, ReceivableChequeBankingOperation operation, 
            int detailedAccountId, DateOnly date, string description, short financialPeriodId)
        {
            Number = number;
            SecondaryNumber = secondaryNumber;
            Operation = operation;
            DetailedAccountId = detailedAccountId;
            Date = date;
            Description = description;
            FinancialPeriodId = financialPeriodId;
        }

        public long Number { get; private set; }
        public string SecondaryNumber { get; private set; }
        public ReceivableChequeBankingOperation Operation { get; private set; }
        //public short OperationId { get; private set; }
        //public short SubsidiaryAccountId { get; private set; }
        public int DetailedAccountId { get; private set; }
        public DateOnly Date { get; private set; }
        public string Description { get; private set; }
        public short FinancialPeriodId { get; private set; }

        public IReadOnlyList<ReceivableChequeBankingItem> Items => items;

        public void AddItem(long receivableChequeId) 
        {
            if(items.Any(x => x.Id == receivableChequeId)) 
                return;

            items.Add(new(Id, receivableChequeId));
        }

        public void DeleteItem(long receivableChequeId) 
        {
            var item = items.FirstOrDefault(x => x.ReceivableChequeId == receivableChequeId);

            if (item == null)
                return;

            items.Remove(item);
        }

        public void Update(long number, string secondaryNumber, int detailedAccountId, DateOnly date, string description)
        {
            Number = number;
            SecondaryNumber = secondaryNumber;
            DetailedAccountId = detailedAccountId;
            Date = date;
            Description = description;
        }

        public void Delete() 
        {
            RaiseDeletedEvent();
        }

        public void FinalizeCreation()
        {
            RaiseCreatedEvent();
        }

        public void FinalizeUpdate()
        {
            RaiseUpdatedEvent();
        }
    }

    public class ReceivableChequeBankingItem : Entity<long> 
    {
        private ReceivableChequeBankingItem()
        {
        }

        public ReceivableChequeBankingItem(long receivableChequeBankingId, long receivableChequeId)
        {
            ReceivableChequeBankingId = receivableChequeBankingId;
            ReceivableChequeId = receivableChequeId;
        }

        public long ReceivableChequeBankingId { get; private set; }
        public long ReceivableChequeId { get; private set; }
        //public short SubsidiaryAccountId { get; private set; }
        //public int DetailedAccountId { get; private set; }
        //public decimal Amount { get; private set; }
    }

    public enum ReceivableChequeBankingOperation 
    {
        Deposit = 1,
        Collect = 2,
        Protest = 3
    }
}
