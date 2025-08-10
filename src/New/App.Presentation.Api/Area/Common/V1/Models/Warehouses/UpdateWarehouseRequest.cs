namespace App.Presentation.Api.Area.Common.V1.Models.Warehouses
{
    public class UpdateWarehouseRequest
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }
        public int Version { get; set; }
    }

}
