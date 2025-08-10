using App.Shared.Enums;

namespace App.Presentation.Api.Area.Sales.V1.Models.SalesInvoices
{
    public class UpdateSalesInvoiceRequest
    {
        public long Number { get; set; }
        public int PartyId { get; set; }
        public short SaleTypeId { get; set; }
        public DateOnly IssueDate { get; set; }
        public decimal ExtraDiscountAmount { get; set; }
        public string Description { get; set; }
        public List<Entry> Items { get; set; } = [];
        public List<Claim> Claims { get; set; } = [];
        public int Version { get; set; }

        public record Entry(long id, int ItemId, string ItemCode, short WarehouseId, short UnitId, decimal Quantity, decimal UnitPrice,
            decimal DiscountAmount, decimal TaxAmount, decimal DutyAmount, decimal AdditionAmount, string Description, ChangeType ChangeType);

        public record Claim(long id, string key, string value, ChangeType ChangeType);
    }
}
