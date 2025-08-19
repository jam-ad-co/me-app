namespace App.Presentation.Api.Area.Trade.V1.Models.SalesPrices
{
    public class CreateOrUpdateSalesPricesRequest
    {
        public int ItemmId { get; set; }
        public short SaleTypeId { get; set; }
        public short UnitId { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
    }

    public class DeleteSalesPricesRequest
    {
        public int ItemmId { get; set; }
        public short SaleTypeId { get; set; }
        public short UnitId { get; set; }
    }
}
