using App.Core.Domain.Common.Items;

namespace App.Presentation.Api.Area.Common.V1.Models.Items
{
    public class CreateItemRequest
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public ItemType Type { get; set; }
        public short PrimaryUnitId { get; set; }
        public decimal DefaultTaxPercent { get; set; }
        public decimal DefaultDutyPercent { get; set; }
        public bool IsExemptFromPurchaseTaxesAndDuties { get; set; }
        public bool IsExemptFromSalesTaxesAndDuties { get; set; }
        public decimal? MinimumStockLevel { get; set; }
        public decimal? MaximumStockLevel { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public short? DefaultStockId { get; set; }
        public List<ExtraCode> ExtraCodes { get; set; }
        public List<ExtraUnit> ExtraUnits { get; set; }

        public class ExtraCode
        {
            public string Code { get; set; }
            public short? UnitId { get; set; }
        }

        public class ExtraUnit
        {
            public short UnitId { get; set; }
            public decimal ConversionRate { get; set; }
        }
    }
}
