namespace App.Framework.Domain.DomainEvents
{
    public interface IDomainEventHandler<TDomainEvent> 
        where TDomainEvent : IDomainEvent
    {
        Task HandleAsync(TDomainEvent domainEvent, CancellationToken cancellationToken = default);
    }
}
