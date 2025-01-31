using App.Core.Domain.Categories.Contracts;
using App.Framework.ApplicationServices;
using App.Framework.Exceptions;
using App.Framework.Validation.Throw;

namespace App.Core.ApplicationServices.Categories.Commands
{
    public class DeleteCategoryCommandHandler : CommandHandler<DeleteCategoryCommand>
    {
        private readonly ICategoriesRepository categoriesRepository;

        public DeleteCategoryCommandHandler(ICategoriesRepository categoriesRepository)
        {
            this.categoriesRepository = categoriesRepository;
        }

        public override async Task HandleAsync(DeleteCategoryCommand command, CancellationToken cancellationToken = default)
        {
            var category = await categoriesRepository.GetAsync(command.Id, cancellationToken);
            category.IfNull().Throw<NotFoundException>();

            category.Delete();

            await categoriesRepository.RemoveAsync(category);
        }
    }

}
