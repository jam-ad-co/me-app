using App.Core.ApplicationServices.Units.DTOs;
using App.Core.Domain.Units.Contracts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Throw;
using App.Framework.Validation.Throw;
using Microsoft.EntityFrameworkCore;

namespace App.Core.ApplicationServices.Units.Queries
{
    public class GetUnitByIdQueryHandler : QueryHandler<GetUnitByIdQuery, UnitDto>
    {
        private readonly IUnitsRepository unitsRepository;

        public GetUnitByIdQueryHandler(IUnitsRepository unitsRepository)
        {
            this.unitsRepository = unitsRepository;
        }

        public override async Task<UnitDto> HandleAsync(GetUnitByIdQuery query, CancellationToken cancellationToken = default)
        {
            var unit = await unitsRepository.GetAll()
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == query.Id, cancellationToken);

            unit.IfNull().Throw<NotFoundException>();

            return new UnitDto()
            {
                Id = unit.Id,
                Title = unit.Title,
                Version = unit.Version
            };
        }
    }
}
