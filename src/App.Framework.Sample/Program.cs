using App.Framework;
using App.Framework.ApplicationServices;
using App.Framework.Domain.DomainEvents;
using App.Framework.EntityFrameworkCore.Interceptors;
using App.Framework.Sample;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddFramework(configuration =>
{
    configuration.AssemblyNamesForLoad = ["App.Framework", "App.Core", "App.Presentation"];
    configuration.AddApplicationServices();
});

builder.Services.AddScoped<IDomainEventPublisher, InMemoryDomainEventPublisher>();
builder.Services.AddScoped<TransactionalDomainEventPublisherInterceptor>();
builder.Services.AddDbContext<SampleDbContext>((sp, options) =>
{
    var interseptor = sp.GetRequiredService<TransactionalDomainEventPublisherInterceptor>();
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default"))
        .AddInterceptors(interseptor);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
