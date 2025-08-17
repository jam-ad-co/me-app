using App.Core.ApplicationServices.Common.BarcodeTemplates.Commands;
using App.Framework.AspNetCore;
using App.Presentation.Api.Area.Common.V1.Models.BarcodeTemplates;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Area.Common.V1.Controllers
{
    [Area("Common")]
    [Route("api/v1/common/barcode-templates")]
    public class BarcodeTemplatesController : ApplicationController 
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateBarcodeTemplateRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateBarcodeTemplateCommand(request.Title, request.Mask, request.Type, request.IsActive, request.Description);

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutAsync([FromRoute] int id, [FromBody] UpdateBarcodeTemplateRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateBarcodeTemplateCommand(id, request.Title, request.Mask, request.Type, request.IsActive, request.Description, request.Version);

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] int id, CancellationToken cancellationToken)
        {
            var command = new DeleteBarcodeTemplateCommand(id);

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
