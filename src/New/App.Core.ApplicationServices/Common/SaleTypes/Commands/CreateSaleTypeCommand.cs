using App.Core.Domain.Common.SaleTypes;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.SaleTypes.Commands
{
    public class CreateSaleTypeCommand : ICommand<short>
    {
        public CreateSaleTypeCommand(string title)
        {
            Title = title;
        }

        public string Title { get; set; }
    }

    public class CreateSaleTypeCommandHandler : ApplicationCommandHandler<CreateSaleTypeCommand, short>
    {
        private readonly ISaleTypesRepository saleTypesRepository;

        public CreateSaleTypeCommandHandler(ISaleTypesRepository saleTypesRepository)
        {
            this.saleTypesRepository = saleTypesRepository;
        }

        public override async Task<short> HandleAsync(CreateSaleTypeCommand command, CancellationToken cancellationToken = default)
        {
            var titileExists = await saleTypesRepository.TitleExistsAsync(command.Title, cancellationToken);
            titileExists.IfTrue().Throw(SaleTypeExceptions.SaleTypeTitleConflictException);

            var id = await saleTypesRepository.GenerateNextIdAsync(cancellationToken);
            var saleType = new SaleType(id, command.Title);

            await saleTypesRepository.AddAsync(saleType, cancellationToken);

            return id;
        }
    }
}
