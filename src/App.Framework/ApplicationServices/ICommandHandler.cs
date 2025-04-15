using App.Framework.ApplicationServices.Pipeline;

namespace App.Framework.ApplicationServices
{
    public interface ICommandHandler<TCommand, TResponse> : IRequestHandler<TCommand, TResponse>
        where TCommand : ICommand<TResponse>
    {
    }

    public interface ICommandHandler<TCommand> : ICommandHandler<TCommand, VoidType>
        where TCommand : ICommand
    {
    }

    public abstract class CommandHandler<TCommand, TResponse> : ICommandHandler<TCommand, TResponse>
        where TCommand : ICommand<TResponse>
    {
        public PipelineContext Context { get; set; }
        public abstract Task<TResponse> HandleAsync(TCommand command, CancellationToken cancellationToken = default);
    }

    public abstract class CommandHandler<TCommand> : ICommandHandler<TCommand>
        where TCommand : ICommand
    {
        public PipelineContext Context { get; set; }
        async Task<VoidType> IRequestHandler<TCommand, VoidType>.HandleAsync(TCommand command, CancellationToken cancellationToken)
        {
            await HandleAsync(command, cancellationToken);
            return await VoidType.Task;
        }

        public abstract Task HandleAsync(TCommand command, CancellationToken cancellationToken = default);
    }
}
