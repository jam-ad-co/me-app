using App.Core.Domain.SaleTypes.Contracts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.SaleTypes.Commands
{
    public class DeleteSaleTypeCommandHandler : CommandHandler<DeleteSaleTypeCommand>
    {
        private readonly ISaleTypesRepository saleTypesRepository;

        public DeleteSaleTypeCommandHandler(ISaleTypesRepository saleTypesRepository)
        {
            this.saleTypesRepository = saleTypesRepository;
        }

        public override async Task HandleAsync(DeleteSaleTypeCommand command, CancellationToken cancellationToken = default)
        {
            var saleType = await saleTypesRepository.GetAsync(command.Id, cancellationToken);

            saleType.IfNull().Throw<NotFoundException>();

            saleType.Delete();
        }
    }

}
