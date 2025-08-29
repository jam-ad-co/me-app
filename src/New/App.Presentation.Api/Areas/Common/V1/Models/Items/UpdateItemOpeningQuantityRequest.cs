namespace App.Presentation.Api.Areas.Common.V1.Models.Items
{
    public class UpdateItemOpeningQuantityRequest 
    {
        public short WarehouseId { get; set; }
        public decimal Quantity { get; set; }
        public decimal PurchasePrice { get; set; }
    }
}
