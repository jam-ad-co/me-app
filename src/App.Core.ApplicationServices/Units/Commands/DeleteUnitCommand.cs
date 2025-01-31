using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Units.Commands
{
    public class DeleteUnitCommand : ICommand
    {
        public DeleteUnitCommand(long id)
        {
            Id = id;
        }

        public long Id { get; set; }
    }
}
