using App.Core.ApplicationServices.Categories.DTOs;
using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Categories.Queries
{
    public class GetCategoryByIdQuery : IQuery<CategoryDto>
    {
        public GetCategoryByIdQuery(long id)
        {
            Id = id;
        }

        public long Id { get; set; }
    }
}
