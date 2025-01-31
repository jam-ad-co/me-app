using App.Core.Domain.Categories.Contracts;
using App.Core.Domain.Categories.Entities;
using App.Core.Domain.Categories.Exceptions;
using App.Framework.ApplicationServices;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Categories.Commands
{
    public class CreateCategoryCommandHandler : CommandHandler<CreateCategoryCommand, long>
    {
        private readonly ICategoriesRepository categoriesRepository;

        public CreateCategoryCommandHandler(ICategoriesRepository categoriesRepository)
        {
            this.categoriesRepository = categoriesRepository;
        }

        public override async Task<long> HandleAsync(CreateCategoryCommand command, CancellationToken cancellationToken = default)
        {
            var titleAndTypeExists = await categoriesRepository.TitleAndTypeExistsAsync(command.Title, command.Type, cancellationToken);
            titleAndTypeExists.IfTrue().Throw<CategoryTitleConflictException>();

            var id = await categoriesRepository.GenerateNextIdAsync(cancellationToken);
            var category = new Category(id, command.Title, command.Type);

            await categoriesRepository.AddAsync(category, cancellationToken);

            return id;
        }
    }


}
