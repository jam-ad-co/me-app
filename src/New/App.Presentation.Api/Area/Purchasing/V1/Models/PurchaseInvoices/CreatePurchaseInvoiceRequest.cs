namespace App.Presentation.Api.Area.Purchasing.V1.Models.PurchaseInvoices
{
    public class CreatePurchaseInvoiceRequest
    {
        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public int PartyId { get; set; }
        public DateOnly IssueDate { get; set; }
        public string Description { get; set; }
        public List<Entry> Items { get; set; } = [];

        public record Entry(int ItemId, string ItemCode, short WarehouseId, short UnitId, decimal Quantity, decimal UnitPrice,
            decimal DiscountAmount, decimal TaxAmount, decimal DutyAmount, decimal AdditionAmount, string Description);
    }
}
