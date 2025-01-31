using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Units.Commands
{
    public class UpdateUnitCommand : ICommand
    {
        public UpdateUnitCommand(long id, string title, int version)
        {
            Id = id;
            Title = title;
            Version = version;
        }

        public long Id { get; set; }
        public string Title { get; set; }
        public int Version { get; set; }
    }
}
