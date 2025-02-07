using App.Core.ApplicationServices.SaleTypes.DTOs;
using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.SaleTypes.Queries
{
    public class GetSaleTypeByIdQuery : IQuery<SaleTypeDto>
    {
        public GetSaleTypeByIdQuery(long id)
        {
            Id = id;
        }

        public long Id { get; set; }
    }
}
