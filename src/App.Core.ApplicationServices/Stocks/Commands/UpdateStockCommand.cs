using App.Framework.ApplicationServices;

namespace App.Core.ApplicationServices.Stocks.Commands
{
    public class UpdateStockCommand : ICommand
    {
        public UpdateStockCommand(long id, string code, string title, int version)
        {
            Id = id;
            Code = code;
            Title = title;
            Version = version;
        }

        public long Id { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public int Version { get; set; }
    }
}
