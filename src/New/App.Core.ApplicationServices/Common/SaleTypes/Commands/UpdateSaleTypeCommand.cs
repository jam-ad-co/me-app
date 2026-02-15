using App.Core.Domain.Common.SaleTypes;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using App.Shared.ApplicationsServices;

namespace App.Core.ApplicationServices.Common.SaleTypes.Commands
{
    public class UpdateSaleTypeCommand : ICommand
    {
        public UpdateSaleTypeCommand(short id, string title, int? version)
        {
            Id = id;
            Title = title;
            Version = version;
        }

        public short Id { get; set; }
        public string Title { get; set; }
        public int? Version { get; set; }
    }

    public class UpdateSaleTypeCommandHandler : ApplicationCommandHandler<UpdateSaleTypeCommand>
    {
        private readonly ISaleTypesRepository saleTypesRepository;

        public UpdateSaleTypeCommandHandler(ISaleTypesRepository saleTypesRepository)
        {
            this.saleTypesRepository = saleTypesRepository;
        }

        public override async Task HandleAsync(UpdateSaleTypeCommand command, CancellationToken cancellationToken = default)
        {
            var saleType = await saleTypesRepository.FindByIdAsync(command.Id, cancellationToken);

            saleType.IfNull().Throw<NotFoundException>();

            saleType.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            if (saleType.Title != command.Title) 
            {
                var titleExists = await saleTypesRepository.TitleExistsAsync(command.Title, cancellationToken);
                titleExists.IfTrue().Throw(SaleTypeExceptions.SaleTypeTitleConflictException);
            }

            saleType.Update(command.Title);
        }
    }
}
