using App.Core.ApplicationServices.Units.DTOs;
using App.Core.ApplicationsServices;
using App.Core.Domain.Units.Contracts;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace App.Core.ApplicationServices.Units.Queries
{
    public class GetAllUnitsQueryHandler : ApplicationQueryHandler<GetAllUnitsQuery, List<UnitDto>>
    {
        private readonly IUnitsRepository unitsRepository;

        public GetAllUnitsQueryHandler(IUnitsRepository unitsRepository)
        {
            this.unitsRepository = unitsRepository;
        }

        public override async Task<List<UnitDto>> HandleAsync(GetAllUnitsQuery query, CancellationToken cancellationToken = default)
        {
            var result = await unitsRepository.GetAll()
                .AsNoTracking()
                .OrderBy(x => x.Title)
                .Select(x => UnitDto.FromUnit(x))
                .ToListAsync(cancellationToken);

            return result;
        }
    }
}
