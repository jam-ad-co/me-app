using App.Core.Domain.SaleTypes.Contracts;
using App.Core.Domain.SaleTypes.Exceptions;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.SaleTypes.Commands
{
    public class UpdateSaleTypeCommandHandler : CommandHandler<UpdateSaleTypeCommand>
    {
        private readonly ISaleTypesRepository saleTypesRepository;

        public UpdateSaleTypeCommandHandler(ISaleTypesRepository saleTypesRepository)
        {
            this.saleTypesRepository = saleTypesRepository;
        }

        public override async Task HandleAsync(UpdateSaleTypeCommand command, CancellationToken cancellationToken = default)
        {
            var saleType = await saleTypesRepository.GetAsync(command.Id, cancellationToken);

            saleType.IfNull().Throw<NotFoundException>();

            saleType.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            var titleIsDuplicate = await saleTypesRepository.TitleExistsAsync(saleType.Id, command.Title, cancellationToken);
            titleIsDuplicate.IfTrue().Throw<SaleTypeTitleConflictException>();

            saleType.Update(command.Title);
        }
    }

}
