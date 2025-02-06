using App.Core.Domain.Units.Entities;

namespace App.Core.ApplicationServices.Units.DTOs
{
    public class UnitDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public int Version { get; set; }

        public static UnitDto FromUnit(Unit unit)
        {
            return new UnitDto()
            {
                Id = unit.Id,
                Title = unit.Title,
                Version = unit.Version,
            };
        }
    }

}
