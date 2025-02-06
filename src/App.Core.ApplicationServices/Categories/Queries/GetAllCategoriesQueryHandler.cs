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
            var result = await categoriesRepository.GetAll()
                .Where(x => x.Type == query.Type)
                .OrderBy(x => x.Title)
                .Select(x => CategoryDto.FromCategory(x))
                .ToListAsync(cancellationToken);

            return result;
        }
    }


}
