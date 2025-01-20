using App.Framework;
using App.Framework.ApplicationServices;
using App.Framework.ApplicationServices.Pipeline;
using App.Framework.Domain.DomainEvents;
using App.Framework.EntityFrameworkCore.Interceptors;
using App.Framework.Sample;
using App.Framework.Sample.Controllers;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();


builder.Services.AddScoped<IRequestHandler<SampleCommand, string>, SampleCommandHandler>();
builder.Services.AddScoped<IRequestHandler<SampleQuery, string>, SampleQueryHandler>();
builder.Services.AddFramework(options =>
{
    options.AssemblyNamesForLoad = ["App.Framework", "App.Core", "App.Presentation"];
});

builder.Services.AddApplicationServices();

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
