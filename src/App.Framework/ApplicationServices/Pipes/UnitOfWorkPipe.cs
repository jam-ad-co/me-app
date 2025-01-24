using App.Framework.ApplicationServices.Pipeline;
using App.Framework.Domain.Uow;

namespace App.Framework.ApplicationServices.Pipes
{
    public class UnitOfWorkPipe : Pipe
    {
        private readonly IUnitOfWork unitOfWork;

        public UnitOfWorkPipe(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }
        public override async Task<TResponse> InvokeAsync<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
        {
            try
            {
                await unitOfWork.BeginTransactionAsync(cancellationToken);
                var result = await Next.InvokeAsync(request, cancellationToken);
                await unitOfWork.CommitTransactionAsync(cancellationToken);

                return result;
            }
            catch (Exception)
            {
                await unitOfWork.RollbackTransactionAsync(cancellationToken);
                throw;
            }
        }
    }
}