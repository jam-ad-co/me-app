namespace App.Presentation.Api.Area.Common.V1.Models.CostCenter
{
    public class CreateCostCenterRequest
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }
    }

    public class UpdateCostCenterRequest
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }
        public int Version { get; set; }
    }
}
