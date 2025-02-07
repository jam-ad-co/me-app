using App.Core.Domain.SaleTypes.Entities;

namespace App.Core.ApplicationServices.SaleTypes.DTOs
{
    public class SaleTypeDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public int Version { get; set; }

        public static SaleTypeDto FromSaleType(SaleType saleType)
        {
            return new SaleTypeDto()
            {
                Id = saleType.Id,
                Title = saleType.Title,
                Version = saleType.Version,
            };
        }
    }
}
