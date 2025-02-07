using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.SaleTypes.Commands
{
    public class UpdateSaleTypeCommand : ICommand
    {
        public UpdateSaleTypeCommand(long id, string title, int version)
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
