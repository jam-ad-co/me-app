using App.Framework.ApplicationServices.Pipeline;
using Microsoft.AspNetCore.Http;

namespace App.Shared.ApplicationsServices
{
    public class ApplicationPipelineContextFactory : DefaultPipelineContextFactory
    {
        public const string FinancialPeriodIdKey = "X-FinancialPeriodId";
        public const string UserKey = "X-UserId";

        private readonly IHttpContextAccessor httpContextAccessor;

        public ApplicationPipelineContextFactory(IHttpContextAccessor httpContextAccessor)
        {
            this.httpContextAccessor = httpContextAccessor;
        }

        public override PipelineContext Create(IServiceProvider serviceProvider)
        {
            var context = base.Create(serviceProvider);

            context.Items[FinancialPeriodIdKey] = httpContextAccessor.HttpContext.Items[FinancialPeriodIdKey];
            context.Items[UserKey] = httpContextAccessor.HttpContext.User;

            return context;
        }
    }

    public class ApplicationRequestContext 
    {
        public short FinancialPeriodId { get; set; }
        public short UserId { get; set; }
    }
}
