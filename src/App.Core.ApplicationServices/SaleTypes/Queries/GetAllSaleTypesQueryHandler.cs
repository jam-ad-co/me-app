using App.Core.ApplicationServices.SaleTypes.DTOs;
using App.Core.Domain.SaleTypes.Contracts;
using App.Framework.ApplicationServices;
using Microsoft.EntityFrameworkCore;

namespace App.Core.ApplicationServices.SaleTypes.Queries
{
    public class GetAllSaleTypesQueryHandler : QueryHandler<GetAllSaleTypesQuery, List<SaleTypeDto>>
    {
        private readonly ISaleTypesRepository saleTypesRepository;

        public GetAllSaleTypesQueryHandler(ISaleTypesRepository saleTypesRepository)
        {
            this.saleTypesRepository = saleTypesRepository;
        }

        public override async Task<List<SaleTypeDto>> HandleAsync(GetAllSaleTypesQuery query, CancellationToken cancellationToken = default)
        {
            var result = await saleTypesRepository.GetAll()
                .AsNoTracking()
                .OrderBy(X => X.Title)
                .Select(x => SaleTypeDto.FromSaleType(x))
                .ToListAsync();

            return result;
        }
    }

}
