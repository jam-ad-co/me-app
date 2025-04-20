using App.Core.Domain.Entites;

namespace App.Core.Domain.Common.SaleTypes.Entities
{
    public class SaleType : AuditableVersionedApplicationAggregateRoot<SaleType, short>
    {
        public const int TitleMaxLength = 256;

        private SaleType()
        {
        }

        public SaleType(short id, string title)
        {
            Id = id;
            Title = title;

            RaiseCreatedEvent();
        }

        public string Title { get; private set; }

        public void Update(string title)
        {
            Title = title;

            RaiseUpdatedEvent();
        }

        public void Delete()
        {
            RaiseDeletedEvent();
        }
    }
}
