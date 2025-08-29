using App.Core.ApplicationServices.Common.BarcodeTemplates.Commands;
using App.Framework.AspNetCore;
using App.Presentation.Api.Areas.Common.V1.Models.BarcodeTemplates;
using App.Shared.AspNetCore;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Areas.Common.V1.Controllers
{
    [Area("Common")]
    [Route("api/v1/common/barcode-templates")]
    public class BarcodeTemplatesController : ApplicationController 
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateOrUpdateBarcodeTemplateRequest model, CancellationToken cancellationToken)
        {
            var command = new CreateBarcodeTemplateCommand(model.Title, model.Mask, model.Type, model.IsActive, model.Description);

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutAsync([FromRoute] int id, [FromBody] CreateOrUpdateBarcodeTemplateRequest model, CancellationToken cancellationToken)
        {
            var command = new UpdateBarcodeTemplateCommand(id, model.Title, model.Mask, model.Type, model.IsActive, 
                model.Description, Request.GetIfMatchHeader());

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] int id, CancellationToken cancellationToken)
        {
            var command = new DeleteBarcodeTemplateCommand(id, Request.GetIfMatchHeader());

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
