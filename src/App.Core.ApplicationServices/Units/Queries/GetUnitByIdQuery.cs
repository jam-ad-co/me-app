using App.Core.ApplicationServices.Units.DTOs;
using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Units.Queries
{
    public class GetUnitByIdQuery : IQuery<UnitDto>
    {
        public GetUnitByIdQuery(long id)
        {
            Id = id;
        }

        public long Id { get; set; }
    }
}
