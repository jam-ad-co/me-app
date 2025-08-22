using App.Framework.ApplicationServices.Pipeline;
using Microsoft.AspNetCore.Http;

namespace App.Shared.ApplicationsServices
{
    public class ApplicationPipelineContextFactory : DefaultPipelineContextFactory
    {
        public const string FiscalPeriodIdKey = "X-FiscalPeriodId";
        public const string UserKey = "X-UserId";
        public const string IfMatch = "If-Match";

        private readonly IHttpContextAccessor httpContextAccessor;

        public ApplicationPipelineContextFactory(IHttpContextAccessor httpContextAccessor)
        {
            this.httpContextAccessor = httpContextAccessor;
        }

        public override PipelineContext Create(IServiceProvider serviceProvider)
        {
            var context = base.Create(serviceProvider);

            context.Items[FiscalPeriodIdKey] = httpContextAccessor.HttpContext.Items[FiscalPeriodIdKey];
            context.Items[UserKey] = httpContextAccessor.HttpContext.User;
            context.Items[IfMatch] = httpContextAccessor.HttpContext.Request.Headers[IfMatch];

            return context;
        }
    }

    public class ApplicationRequestContext 
    {
        public short FiscalPeriodId { get; set; }
        public short UserId { get; set; }
        public string IfMatch { get; set; }
    }
}
