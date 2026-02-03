using App.Core.ApplicationServices.Common.Expenses.Commands;
using App.Framework.AspNetCore;
using App.Presentation.Api.Areas.Common.V1.Models.Expenses;
using App.Shared.AspNetCore;
using Microsoft.AspNetCore.Mvc;

namespace App.Presentation.Api.Areas.Common.V1.Controllers
{
    [Area("Common")]
    [Route("api/v1/common/expenses")]
    public class ExpensesController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateOrUpdateExpenseRequest model, CancellationToken cancellationToken)
        {
            var command = new CreateExpenseCommand(model.Code, model.Title, model.IsActive);

            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutAsync([FromRoute] int id, [FromBody] CreateOrUpdateExpenseRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateExpenseCommand(id, request.Code, request.Title, request.IsActive, Request.GetIfMatchHeader());

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteAsync([FromRoute] int id, CancellationToken cancellationToken)
        {
            var command = new DeleteExpenseCommand(id, Request.GetIfMatchHeader());

            await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.NoContent();
        }
    }
}
