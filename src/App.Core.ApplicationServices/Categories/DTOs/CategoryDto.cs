using App.Core.Domain.Categories.Entities;

namespace App.Core.ApplicationServices.Categories.DTOs
{
    public class CategoryDto
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public int Version { get; set; }

        public static CategoryDto FromCategory(Category category)
        {
            return new CategoryDto()
            {
                Id = category.Id,
                Title = category.Title,
                Version = category.Version,
            };
        }
    }

}
