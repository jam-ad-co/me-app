namespace App.Framework.Domain.Entities
{
    public interface IEntity 
    {
    }

    public abstract class Entity<TPrimaryKey> : IEntity
    {
        public TPrimaryKey Id { get; protected set; }
    }


}
