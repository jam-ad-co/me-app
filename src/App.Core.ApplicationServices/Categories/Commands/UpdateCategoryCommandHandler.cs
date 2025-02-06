using App.Core.Domain.Categories.Contracts;
using App.Core.Domain.Categories.Exceptions;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Categories.Commands
{
    public class UpdateCategoryCommandHandler : CommandHandler<UpdateCategoryCommand>
    {
        private readonly ICategoriesRepository categoriesRepository;

        public UpdateCategoryCommandHandler(ICategoriesRepository categoriesRepository)
        {
            this.categoriesRepository = categoriesRepository;
        }

        public override async Task HandleAsync(UpdateCategoryCommand command, CancellationToken cancellationToken = default)
        {
            var category = await categoriesRepository.GetAsync(command.Id, cancellationToken);
            
            category.IfNull().Throw<NotFoundException>();

            category.IfVersionNotEqual(command.Version).Throw<ConcurrencyException>();

            var titleAndTypeExists = await categoriesRepository.TitleAndTypeExistsAsync(command.Id, command.Title, command.Type, cancellationToken);
            titleAndTypeExists.IfTrue().Throw<CategoryTitleConflictException>();

            category.Update(command.Title, command.Type);
        }
    }
}
