using App.Core.Domain.Common.SaleTypes;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.SaleTypes.Commands
{
    public class DeleteSaleTypeCommand : ICommand
    {
        public DeleteSaleTypeCommand(short id)
        {
            Id = id;
        }

        public short Id { get; set; }
    }

    public class DeleteSaleTypeCommandHandler : ApplicationCommandHandler<DeleteSaleTypeCommand>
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

            await saleTypesRepository.RemoveAsync(saleType, cancellationToken);
        }
    }
}
