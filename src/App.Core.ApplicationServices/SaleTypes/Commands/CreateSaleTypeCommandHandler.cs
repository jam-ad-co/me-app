using App.Core.Domain.SaleTypes.Contracts;
using App.Core.Domain.SaleTypes.Entities;
using App.Core.Domain.SaleTypes.Exceptions;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.SaleTypes.Commands
{
    public class CreateSaleTypeCommandHandler : CommandHandler<CreateSaleTypeCommand, long>
    {
        private readonly ISaleTypesRepository saleTypesRepository;

        public CreateSaleTypeCommandHandler(ISaleTypesRepository saleTypesRepository)
        {
            this.saleTypesRepository = saleTypesRepository;
        }

        public override async Task<long> HandleAsync(CreateSaleTypeCommand command, CancellationToken cancellationToken = default)
        {
            var titleIsDuplicate = await saleTypesRepository.TitleExistsAsync(command.Title, cancellationToken);
            titleIsDuplicate.IfTrue().Throw<SaleTypeTitleConflictException>();

            var id = await saleTypesRepository.GenerateNextIdAsync(cancellationToken);
            var saleType = new SaleType(id, command.Title);

            await saleTypesRepository.AddAsync(saleType, cancellationToken);

            return id;
        }
    }

}
