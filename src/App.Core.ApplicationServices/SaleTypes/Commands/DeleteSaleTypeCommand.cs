using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.SaleTypes.Commands
{
    public class DeleteSaleTypeCommand : ICommand
    {
        public DeleteSaleTypeCommand(long id)
        {
            Id = id;
        }

        public long Id { get; set; }
    }

}
