using App.Core.ApplicationServices.SaleTypes.DTOs;
using App.Core.Domain.SaleTypes.Contracts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.SaleTypes.Queries
{
    public class GetSaleTypeByIdQueryHandler : QueryHandler<GetSaleTypeByIdQuery, SaleTypeDto>
    {
        private readonly ISaleTypesRepository saleTypesRepository;

        public GetSaleTypeByIdQueryHandler(ISaleTypesRepository saleTypesRepository)
        {
            this.saleTypesRepository = saleTypesRepository;
        }

        public override async Task<SaleTypeDto> HandleAsync(GetSaleTypeByIdQuery query, CancellationToken cancellationToken = default)
        {
            var saleType = await saleTypesRepository.GetAsync(query.Id, cancellationToken);

            saleType.IfNull().Throw<NotFoundException>();

            return SaleTypeDto.FromSaleType(saleType);
        }
    }

}
