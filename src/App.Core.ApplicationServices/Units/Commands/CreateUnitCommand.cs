using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Units.Commands
{
    public class CreateUnitCommand : ICommand<long>
    {
        public CreateUnitCommand(string title)
        {
            Title = title;
        }

        public string Title { get; set; }
    }
}
