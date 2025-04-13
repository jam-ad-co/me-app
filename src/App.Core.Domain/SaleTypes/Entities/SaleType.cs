using App.Core.Domain.Entites;

namespace App.Core.Domain.SaleTypes.Entities
{
    public class SaleType : BaseAggregateRoot<SaleType>
    {
        public SaleType(long id, string title)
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
