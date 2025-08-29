using App.Core.Domain.Common.BarcodeTemplates;

namespace App.Presentation.Api.Areas.Common.V1.Models.BarcodeTemplates
{
    public class CreateOrUpdateBarcodeTemplateRequest
    {
        public string Title { get; set; }
        public string Mask { get; set; }
        public BarcodeTemplateType Type { get; set; }
        public bool IsActive { get; set; }
        public string Description { get; set; }
    }
}
