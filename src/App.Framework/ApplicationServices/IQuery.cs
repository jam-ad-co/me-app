using App.Framework.ApplicationServices.Pipeline;

namespace App.Framework.ApplicationServices
{
    public interface IQuery<TResponse> : IRequest<TResponse>
    {
    }
}
