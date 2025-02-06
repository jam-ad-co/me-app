using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Stocks.Commands
{
    public class CreateStockCommand : ICommand<long>
    {
        public CreateStockCommand(string code, string title)
        {
            Code = code;
            Title = title;
        }

        public string Code { get; set; }
        public string Title { get; set; }
    }
}
