using App.Core.Domain.Categories.Entities;

namespace App.Presentation.Api.Controllers.Common.Models.Categories
{
    public class UpdateCategoryModel
    {
        public string Title { get; set; }
        public CategoryType Type { get; set; }
        public int Version { get; set; }
    }

}
