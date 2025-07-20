using App.Framework.ApplicationServices;
using System.Security.Claims;

namespace App.Shared.ApplicationsServices
{
    public abstract class ApplicationCommandHandler<TCommand, TResponse> : CommandHandler<TCommand, TResponse>
        where TCommand : ICommand<TResponse>
    {
        public short FinancialPeriodId => (short)Context.Items[ApplicationPipelineContextFactory.FinancialPeriodIdKey];
        public ClaimsPrincipal User => (ClaimsPrincipal)Context.Items[ApplicationPipelineContextFactory.UserKey];
    }

    public abstract class ApplicationCommandHandler<TCommand> : CommandHandler<TCommand>
        where TCommand : ICommand
    {
        public short FinancialPeriodId => (short)Context.Items[ApplicationPipelineContextFactory.FinancialPeriodIdKey];
        public ClaimsPrincipal User => (ClaimsPrincipal)Context.Items[ApplicationPipelineContextFactory.UserKey];
    }
}
