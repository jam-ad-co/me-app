using App.Framework.ApplicationServices;
using Azure.Core;
using Microsoft.AspNetCore.Mvc;

namespace App.Framework.Sample.Controllers
{
    [ApiController]
    [Route("[controller]/[action]")]
    public class ApplicationController : ControllerBase 
    {
        private readonly CommandPipeline commandPipeline;
        private readonly QueryPipeline queryPipeline;

        public ApplicationController(CommandPipeline commandPipeline,
            QueryPipeline queryPipeline)
        {
            this.commandPipeline = commandPipeline;
            this.queryPipeline = queryPipeline;
        }

        [HttpPost]
        public async Task<IActionResult> SendCommand([FromBody] SampleCommand command, CancellationToken cancellationToken) 
        {
            var result = await commandPipeline.SendAsync(command, cancellationToken);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> SendDelayCommand([FromBody] DelayCommand command, CancellationToken cancellationToken)
        {
            var result = await commandPipeline.SendAsync(command, cancellationToken);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> SendQuery([FromBody] SampleQuery query, CancellationToken cancellationToken)
        {
            var result = await queryPipeline.SendAsync(query, cancellationToken);
            return Ok(result);
        }
    }

    public class SampleCommand : ICommand<string> 
    {
        public string Echo { get; set; }
    }

    public class SampleCommandHandler : CommandHandler<SampleCommand, string>
    {
        public override Task<string> HandleAsync(SampleCommand command, CancellationToken cancellationToken = default)
        {
            return Task.FromResult($"command: {command.Echo}");
        }
    }

    public class DelayCommand : ICommand
    {
        public int delay { get; set; } = 1000;
    }

    public class DelayCommandHandler : CommandHandler<DelayCommand>
    {
        public override Task HandleAsync(DelayCommand command, CancellationToken cancellationToken = default)
        {
            System.Threading.Thread.Sleep(command.delay);
            return Task.CompletedTask;
        }
    }

    public class SampleQuery : IQuery<string>
    {
        public string Echo { get; set; }
    }

    public class SampleQueryHandler : QueryHandler<SampleQuery, string>
    {
        public override Task<string> HandleAsync(SampleQuery query, CancellationToken cancellationToken = default)
        {
            return Task.FromResult($"query: {query.Echo}");
        }
    }
}
