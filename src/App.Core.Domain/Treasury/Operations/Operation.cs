using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Entites;

namespace App.Core.Domain.Treasury.Operations
{
    public class Operation : AuditableVersionedApplicationAggregateRoot<Operation, short>
    {
        public const int TitleMaxLenght = 256;

        private Operation()
        {
        }

        public Operation(short id, string title, OperationType type, short subsidiaryAccountId, DetailedAccountType detailedAccountType, bool isActive)
        {
            Id = id;
            Title = title;
            Type = type;
            SubsidiaryAccountId = subsidiaryAccountId;
            DetailedAccountType = detailedAccountType;
            IsActive = isActive;

            RaiseCreatedEvent();
        }

        public string Title { get; private set; }
        public OperationType Type { get; private set; }
        public short SubsidiaryAccountId { get; private set; }
        public DetailedAccountType DetailedAccountType { get; private set; }
        public bool IsActive { get; private set; }

        public void Update(string title, bool isActive)
        {
            Title = title;
            IsActive = isActive;

            RaiseUpdatedEvent();
        }

        public void Delete() 
        {
            RaiseDeletedEvent();
        }
    }
}
