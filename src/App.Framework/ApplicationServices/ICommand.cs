using App.Framework.ApplicationServices.Pipeline;

namespace App.Framework.ApplicationServices
{

    public interface ICommand<TResponse> : IRequest<TResponse>
    {
    }

    public interface ICommand : ICommand<VoidType>
    {
    }
}
