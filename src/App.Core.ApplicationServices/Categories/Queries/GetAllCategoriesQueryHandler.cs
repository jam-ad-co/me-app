using App.Core.ApplicationServices.Categories.DTOs;
using App.Core.Domain.Categories.Contracts;
using App.Framework.ApplicationServices;
using Microsoft.EntityFrameworkCore;

namespace App.Core.ApplicationServices.Categories.Queries
{
    public class GetAllCategoriesQueryHandler : QueryHandler<GetAllCategoriesQuery, List<CategoryDto>>
    {
        private readonly ICategoriesRepository categoriesRepository;

        public GetAllCategoriesQueryHandler(ICategoriesRepository categoriesRepository)
        {
            this.categoriesRepository = categoriesRepository;
        }

        public override async Task<List<CategoryDto>> HandleAsync(GetAllCategoriesQuery query, CancellationToken cancellationToken = default)
        {
            var categories = await categoriesRepository.GetAll()
                .Where(x => x.Type == query.Type)
                .ToListAsync(cancellationToken);

            var result = categories.Select(x => new CategoryDto
            {
                Id = x.Id,
                Title = x.Title,
                Version = x.Version
            }).ToList();

            return result;
        }
    }


}
