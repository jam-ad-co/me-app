using App.Shared.Enums;

namespace App.Presentation.Api.Area.Common.V1.Models.Items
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
        public decimal? MinimumStockLevel { get; set; }
        public decimal? MaximumStockLevel { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public short? DefaultWarehouseId { get; set; }
        public List<ExtraCode> ExtraCodes { get; set; }
        public List<ExtraUnit> ExtraUnits { get; set; }
        public int Version { get; set; }

        public record ExtraCode(int Id, string Code, short? UnitId, ChangeType ChangeType);
        public record ExtraUnit(int Id, short UnitId, decimal ConversionRate, ChangeType ChangeType);
    }
}
