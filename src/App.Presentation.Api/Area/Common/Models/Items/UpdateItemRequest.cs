namespace App.Presentation.Api.Area.Common.Models.Items
{
    public class UpdateItemRequest
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public short PrimaryUnitId { get; set; }
        public decimal DefaultTaxPercent { get; set; }
        public decimal DefaultDutyPercent { get; set; }
        public bool IsExemptFromPurchaseTaxesAndDuties { get; set; }
        public bool IsExemptFromSalesTaxesAndDuties { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public short? DefaultStockId { get; set; }
        public List<(string code, short? unitId)> ExtraCodes { get; set; }
        public List<(short unitId, decimal conversionRate)> ExtraUnits { get; set; }
        public int Version { get; set; }
    }
}
