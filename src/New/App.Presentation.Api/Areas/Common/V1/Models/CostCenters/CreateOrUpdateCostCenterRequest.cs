namespace App.Presentation.Api.Areas.Common.V1.Models.CostCenters
{
    public class CreateOrUpdateCostCenterRequest
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }
    }
}
