using App.Core.ApplicationServices.Categories.DTOs;
using App.Core.Domain.Categories.Contracts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;
using Microsoft.EntityFrameworkCore;

namespace App.Core.ApplicationServices.Categories.Queries
{
    public class GetCategoryByIdQueryHandler : QueryHandler<GetCategoryByIdQuery, CategoryDto>
    {
        private readonly ICategoriesRepository categoriesRepository;

        public GetCategoryByIdQueryHandler(ICategoriesRepository categoriesRepository)
        {
            this.categoriesRepository = categoriesRepository;
        }

        public override async Task<CategoryDto> HandleAsync(GetCategoryByIdQuery query, CancellationToken cancellationToken = default)
        {
            var category = await categoriesRepository.GetAll()
                .FirstOrDefaultAsync(x => x.Id == query.Id, cancellationToken);

            category.IfNull().Throw<NotFoundException>();

            var result = new CategoryDto
            {
                Id = category.Id,
                Title = category.Title,
                Version = category.Version
            };

            return result;
        }
    }
}
