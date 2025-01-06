using App.Framework.DI;
using App.Framework.Domain.DomainEvents;

namespace App.Framework.Sample.Domain.Entities
{
    public class TodoCreatedEvent : IDomainEvent
    {
        public string Title { get; set; }
    }

    public class TodoCreatedEventHandlerOne : IDomainEventHandler<TodoCreatedEvent>
    {
        private readonly SampleDbContext sampleDbContext;

        public TodoCreatedEventHandlerOne(SampleDbContext sampleDbContext)
        {
            this.sampleDbContext = sampleDbContext;
        }
        public async Task HandleAsync(TodoCreatedEvent domainEvent, CancellationToken cancellationToken = default)
        {
            await sampleDbContext.Logs.AddAsync(new Log() { Description = $"Todo created by title: {domainEvent.Title} (one)" }, cancellationToken);
            await sampleDbContext.SaveChangesAsync(cancellationToken);
        }
    }

    public class TodoCreatedEventHandlerTwo : IDomainEventHandler<TodoCreatedEvent>
    {
        private readonly SampleDbContext sampleDbContext;

        public TodoCreatedEventHandlerTwo(SampleDbContext sampleDbContext)
        {
            this.sampleDbContext = sampleDbContext;
        }
        public async Task HandleAsync(TodoCreatedEvent domainEvent, CancellationToken cancellationToken = default)
        {
            await sampleDbContext.Logs.AddAsync(new Log() { Description = $"Todo created by title: {domainEvent.Title} (two)" }, cancellationToken);
            await sampleDbContext.SaveChangesAsync(cancellationToken);
        }
    }
}
