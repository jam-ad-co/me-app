using App.Framework.ApplicationServices;
using Microsoft.Extensions.Primitives;
using System.Security.Claims;

namespace App.Shared.ApplicationsServices
{
    public abstract class ApplicationCommandHandler<TCommand, TResponse> : CommandHandler<TCommand, TResponse>
        where TCommand : ICommand<TResponse>
    {
        public short FiscalPeriodId => (short)Context.Items[ApplicationPipelineContextFactory.FiscalPeriodIdKey];
        public ClaimsPrincipal User => (ClaimsPrincipal)Context.Items[ApplicationPipelineContextFactory.UserKey];
        public string IfMatch => (StringValues)Context.Items[ApplicationPipelineContextFactory.IfMatch];
    }

    public abstract class ApplicationCommandHandler<TCommand> : CommandHandler<TCommand>
        where TCommand : ICommand
    {
        public short FiscalPeriodId => (short)Context.Items[ApplicationPipelineContextFactory.FiscalPeriodIdKey];
        public ClaimsPrincipal User => (ClaimsPrincipal)Context.Items[ApplicationPipelineContextFactory.UserKey];
        public string IfMatch => (StringValues)Context.Items[ApplicationPipelineContextFactory.IfMatch];
    }
}
