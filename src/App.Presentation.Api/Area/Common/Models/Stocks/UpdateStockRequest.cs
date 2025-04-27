namespace App.Presentation.Api.Area.Common.Models.Stocks
{
    public class UpdateStockRequest
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }
        public int Version { get; set; }
    }

}
