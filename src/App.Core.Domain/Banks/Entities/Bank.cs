using App.Core.Domain.Entites;

namespace App.Core.Domain.Banks.Entities
{
    public class Bank : BaseAggregate<Bank>
    {
        public Bank(long id, string title)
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
