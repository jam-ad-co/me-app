using App.Core.Domain.Entites;

namespace App.Core.Domain.Stocks.Entites
{
    public class Stock : BaseAggregateRoot<Stock>
    {
        public Stock(long id, string code, string title)
        {
            Id = id;
            Code = code;
            Title = title;
            IsDefault = false;

            Created();
        }

        public string Code { get; private set; }
        public string Title { get; private set; }
        public bool IsDefault { get; private set; }

        public void Update(string code, string title)
        {
            Code = code;
            Title = title;

            Updated();
        }

        public void SetDefault()
        {
            IsDefault = true;
            Updated();
        }

        public void UnsetDefault()
        {
            IsDefault = false;
            Updated();
        }

        public void Delete()
        {
            Deleted();
        }
    }
}
