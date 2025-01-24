using App.Framework.Domain.Entities;

namespace App.Framework.Sample.Domain.Entities
{
    public class Todo : AggregateRoot<int>
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public TodoStatus Status { get; set; }
    }
    public enum TodoStatus 
    {
        New = 1,
        Doing = 2,
        Done = 3
    }

    public class Log : Entity<int> 
    {
        public string Description { get; set; }
    }
}
