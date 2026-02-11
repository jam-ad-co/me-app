using App.Shared.Enums;

namespace App.Presentation.Api.Areas.Inventory.V1.Models.WarehouseTransfers
{
    public class UpdateWarehouseTransferRequest
    {
        public long Number { get; set; }
        public short FromWarehouseId { get; set; }
        public short ToWarehouseId { get; set; }
        public DateOnly IssueDate { get; set; }
        public string Description { get; set; }

        public List<Line> Lines { get; set; } = [];
        public List<Claim> Claims { get; set; } = [];

        public class Line
        {
            public long Id { get; set; }
            public int ItemId { get; set; }
            public string ItemCode { get; set; }
            public short UnitId { get; set; }
            public decimal Quantity { get; set; }
            public string Description { get; set; }
            public ChangeType ChangeType { get; set; }
        }

        public class Claim
        {
            public long Id { get; set; }
            public string Key { get; set; }
            public string Value { get; set; }
            public ChangeType ChangeType { get; set; }
        }
    }
}
