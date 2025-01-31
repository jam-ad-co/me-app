using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Categories.Commands
{
    public class DeleteCategoryCommand : ICommand
    {
        public DeleteCategoryCommand(long id)
        {
            Id = id;
        }

        public long Id { get; set; }
    }


}
