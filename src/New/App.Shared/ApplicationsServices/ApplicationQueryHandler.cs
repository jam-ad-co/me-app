using App.Framework.ApplicationServices;
using System.Security.Claims;

namespace App.Shared.ApplicationsServices
{
    public abstract class ApplicationQueryHandler<TQuery, TResponse> : QueryHandler<TQuery, TResponse>
        where TQuery : IQuery<TResponse>
    {
        public short FinancialPeriodId => (short)Context.Items[ApplicationPipelineContextFactory.FinancialPeriodIdKey];
        public ClaimsPrincipal User => (ClaimsPrincipal)Context.Items[ApplicationPipelineContextFactory.UserKey];
    }
}
