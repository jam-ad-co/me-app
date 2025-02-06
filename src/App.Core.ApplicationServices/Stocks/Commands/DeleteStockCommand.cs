using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Stocks.Commands
{
    public class DeleteStockCommand : ICommand
    {
        public DeleteStockCommand(long id)
        {
            Id = id;
        }

        public long Id { get; set; }
    }
}
