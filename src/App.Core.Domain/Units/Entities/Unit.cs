using App.Core.Domain.Entites;

namespace App.Core.Domain.Units.Entities
{
    public class Unit : BaseAggregateRoot<Unit>
    {
        public Unit(long id, string title)
        {
            Id = id;
            Title = title;

            Created();
        }

        public string Title { get; private set; }

        public void Update(string name)
        {
            Title = name;

            Updated();
        }

        public void Delete()
        {
            Deleted();
        }
    }
}
