using App.Framework.ApplicationServices;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;

namespace App.Framework.AspNetCore
{
    [ApiController]
    public class ApplicationController : ControllerBase
    {
        public CommandPipeline CommandPipeline => HttpContext.RequestServices.GetRequiredService<CommandPipeline>();
        public QueryPipeline QueryPipeline => HttpContext.RequestServices.GetRequiredService<QueryPipeline>();
    }
}
