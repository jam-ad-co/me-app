using App.Core.Domain.Categories.Entities;
using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Categories.Commands
{
    public class UpdateCategoryCommand : ICommand
    {
        public UpdateCategoryCommand(long id, string title, CategoryType type, int version)
        {
            Id = id;
            Title = title;
            Type = type;
            Version = version;
        }

        public long Id { get; set; }
        public string Title { get; set; }
        public CategoryType Type { get; set; }
        public int Version { get; set; }
    }


}
