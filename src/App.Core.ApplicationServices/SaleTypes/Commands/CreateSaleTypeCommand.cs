using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.SaleTypes.Commands
{
    public class CreateSaleTypeCommand : ICommand<long>
    {
        public CreateSaleTypeCommand(string title)
        {
            Title = title;
        }

        public string Title { get; set; }
    }
}
