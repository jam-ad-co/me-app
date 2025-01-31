using App.Core.ApplicationServices.Categories.DTOs;
using App.Core.Domain.Categories.Entities;
using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Categories.Queries
{
    public class GetAllCategoriesQuery : IQuery<List<CategoryDto>>
    {
        public GetAllCategoriesQuery(CategoryType type)
        {
            Type = type;
        }

        public CategoryType Type { get; set; }
    }


}
