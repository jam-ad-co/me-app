using App.Core.Domain.Entites;

namespace App.Core.Domain.SaleTypes.Entities
{
    public class SaleType : BaseAggregateRoot<SaleType>
    {
        public SaleType(long id, string title)
        {
            Id = id;
            Title = title;

            Created();
        }

        public string Title { get; private set; }

        public void Update(string title)
        {
            Title = title;

            Updated();
        }

        public void Delete()
        {
            Deleted();
        }
    }

}
