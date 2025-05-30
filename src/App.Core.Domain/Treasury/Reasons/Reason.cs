using App.Core.Domain.Accounting.DetailedAccounts;
using App.Core.Domain.Entites;

namespace App.Core.Domain.Treasury.Reasons
{
    public class Reason : AuditableVersionedApplicationAggregateRoot<Reason, short>
    {
        public const int TitleMaxLenght = 256;

        private Reason()
        { 
        }

        public Reason(short id, string title, short subsidiaryAccountId, DetailedAccountType detailedAccountType, bool isActive)
        {
            Id = id;
            Title = title;
            SubsidiaryAccountId = subsidiaryAccountId;
            DetailedAccountType = detailedAccountType;
            IsActive = isActive;

            RaiseCreatedEvent();
        }

        public string Title { get; private set; }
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
