namespace App.Presentation.Api.Area.Common.V1.Models.Warehouses
{
    public class CreateWarehouseRequest
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }
    }
}
