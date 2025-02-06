using App.Core.Domain.Stocks.Entites;

namespace App.Core.ApplicationServices.Stocks.DTOs
{
    public class StockDto
    {
        public long Id { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public bool IsDefault { get; set; }
        public int Version { get; set; }

        public static StockDto FromStock(Stock stock) 
        {
            return new StockDto()
            {
                Id = stock.Id,
                Code = stock.Code,
                Title = stock.Title,
                IsDefault = stock.IsDefault,
                Version = stock.Version
            };
        }
    }
}
