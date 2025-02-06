using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Stocks.Commands
{
    public class SetDefaultStockCommand : ICommand
    {
        public SetDefaultStockCommand(long id)
        {
            Id = id;
        }

        public long Id { get; set; }
    }
}
