using App.Shared.Enums;

namespace App.Presentation.Api.Areas.Trade.V1.Models.PurchaseReturnInvoices
{
    public class UpdatePurchaseReturnInvoiceRequest
    {
        public long Number { get; set; }
        public string SecondaryNumber { get; set; }
        public int PartyId { get; set; }
        public DateOnly IssueDate { get; set; }
        public string Description { get; set; }
        public List<Entry> Items { get; set; } = [];
        public List<Claim> Claims { get; set; } = [];

        public record Entry(long id, int ItemId, string ItemCode, short WarehouseId, short UnitId, decimal Quantity, decimal UnitPrice,
            decimal DiscountAmount, decimal TaxAmount, decimal DutyAmount, decimal AdditionAmount, string Description, ChangeType ChangeType);

        public record Claim(long id, string key, string value, ChangeType ChangeType);
    }
}
