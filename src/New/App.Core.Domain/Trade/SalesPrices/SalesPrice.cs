using App.Shared.Domain.Entites;

namespace App.Core.Domain.Trade.SalesPrices
{
    public class SalesPrice : ProcessableAuditableAggregateRoot<SalesPrice, long>
    {
        private SalesPrice()
        {
        }

        public SalesPrice(long id, int itemId, short saleTypeId, short unitId, decimal price, decimal discount)
        {
            Id = id;
            ItemId = itemId;
            SaleTypeId = saleTypeId;
            UnitId = unitId;
            Price = price;
            Discount = discount;

            RaiseCreatedEvent();
        }

        public int ItemId { get; private set; }
        public short SaleTypeId { get; private set; }
        public short UnitId { get; private set; }
        public decimal Price { get; private set; }
        public decimal Discount { get; private set; }

        public void Update(decimal price, decimal discount)
        {
            Price = price;
            Discount = discount;

            RaiseUpdatedEvent();
        }

        public void Delete() 
        {
            RaiseDeletedEvent();
        }
    }
}
