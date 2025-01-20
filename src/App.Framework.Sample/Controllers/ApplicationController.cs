using App.Framework.ApplicationServices;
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

    public class SampleCommandHandler : ICommandHandler<SampleCommand, string>
    {
        public Task<string> HandleAsync(SampleCommand request, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(request.Echo);
        }
    }

    public class SampleQuery : IQuery<string>
    {
        public string Echo { get; set; }
    }

    public class SampleQueryHandler : IIQueryHandler<SampleQuery, string>
    {
        public Task<string> HandleAsync(SampleQuery request, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(request.Echo);
        }
    }
}
