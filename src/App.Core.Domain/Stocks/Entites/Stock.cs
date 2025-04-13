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

            RaiseCreatedEvent();
        }

        public string Code { get; private set; }
        public string Title { get; private set; }
        public bool IsDefault { get; private set; }

        public void Update(string code, string title)
        {
            Code = code;
            Title = title;

            RaiseUpdatedEvent();
        }

        public void SetDefault()
        {
            IsDefault = true;
            RaiseUpdatedEvent();
        }

        public void UnsetDefault()
        {
            IsDefault = false;
            RaiseUpdatedEvent();
        }

        public void Delete()
        {
            RaiseDeletedEvent();
        }
    }
}
