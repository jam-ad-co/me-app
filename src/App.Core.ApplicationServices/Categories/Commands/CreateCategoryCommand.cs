using App.Core.Domain.Categories.Entities;
using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Categories.Commands
{
    public class CreateCategoryCommand : ICommand<long>
    {
        public CreateCategoryCommand(string title, CategoryType type)
        {
            Title = title;
            Type = type;
        }

        public string Title { get; set; }
        public CategoryType Type { get; set; }
    }
}
