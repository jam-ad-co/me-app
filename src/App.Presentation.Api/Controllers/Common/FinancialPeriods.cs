using App.Core.ApplicationServices.FinancialPeriods;
using App.Core.Domain.Events;
using App.Core.Domain.FinancialPeriods;
using App.Framework.ApplicationServices;
using App.Framework.AspNetCore;
using App.Presentation.Api.Controllers.Common.Models.FinancialPeriods;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace App.Presentation.Api.Controllers.Common
{
    [Route("api/financial-periods")]
    public class FinancialPeriodsController : ApplicationController
    {
        [HttpPost]
        public async Task<IActionResult> PostAsync([FromBody] CreateFinancialPeriodRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateFinancialPeriodCommand(request.Title, request.FromDate, request.ToDate);
            var result = await CommandPipeline.SendAsync(command, cancellationToken);

            return ApiResponse.Ok(result);
        }
    }

    public class FinancialPeriodCreatedHandler : IEntityCreatedHandler<FinancialPeriod>
    {
        public async Task HandleAsync(EntityCreated<FinancialPeriod> domainEvent, CancellationToken cancellationToken = default)
        {
            var financialPeriod = domainEvent.Entity;
            var json = JsonSerializer.Serialize(financialPeriod, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            Console.WriteLine($"**** FinancialPeriod Created: {json}");

            await Task.CompletedTask;
        }
    }
}
