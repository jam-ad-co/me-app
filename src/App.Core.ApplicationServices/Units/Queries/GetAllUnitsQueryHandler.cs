using App.Core.ApplicationServices.Units.DTOs;
using App.Core.Domain.Units.Contracts;
using App.Framework.ApplicationServices;
using Microsoft.EntityFrameworkCore;

namespace App.Core.ApplicationServices.Units.Queries
{
    public class GetAllUnitsQueryHandler : QueryHandler<GetAllUnitsQuery, List<UnitDto>>
    {
        private readonly IUnitsRepository unitsRepository;

        public GetAllUnitsQueryHandler(IUnitsRepository unitsRepository)
        {
            this.unitsRepository = unitsRepository;
        }

        public override async Task<List<UnitDto>> HandleAsync(GetAllUnitsQuery query, CancellationToken cancellationToken = default)
        {
            var units = await unitsRepository.GetAll()
                .AsNoTracking()
                .Select(x => new UnitDto
                {
                    Id = x.Id,
                    Title = x.Title,
                    Version = x.Version
                })
                .ToListAsync(cancellationToken);

            return units;
        }
    }
}
