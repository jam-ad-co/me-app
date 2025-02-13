using App.Core;
using App.Core.Domain.Exceptions;
using App.Framework;
using App.Framework.ApplicationServices;
using App.Framework.ApplicationServices.Pipes;
using App.Framework.Domain.DomainEvents;
using App.Framework.Domain.Uow;
using App.Framework.EntityFrameworkCore.Interceptors;
using App.Framework.EntityFrameworkCore.Uow;
using App.Infrastructures.Persistence;
using App.Presentation.Api.Middlewares;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

#region configure_service

builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddScoped<IUnitOfWork, EFCoreUnitOfWork<ApplicationDbContext>>();
builder.Services.AddFramework(options =>
{
    options.AssemblyNamesForLoad = ["App.Framework", "App.Core", "App.Infrastructures", "App.Presentation"];
    options.AddApplicationServices(options => 
    {
        options.AddCommandPipe<NormalizerPipe>()
            .AddCommandPipe<ValidationPipe>()
            .AddCommandPipe<UnitOfWorkPipe>();
    });

    options.SetDefaultMessages(ApplicationConfiguration.Messages);
});

builder.Services.AddScoped<IDomainEventPublisher, InMemoryDomainEventPublisher>();
builder.Services.AddScoped<TransactionalDomainEventPublisherInterceptor>();
builder.Services.AddDbContext<ApplicationDbContext>((sp, options) =>
{
    var interseptor = sp.GetRequiredService<TransactionalDomainEventPublisherInterceptor>();
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default"))
        .AddInterceptors(interseptor)
        .AddInterceptors(new NumberVersionValueGeneratorInterceptor());
});

#endregion

var app = builder.Build();

#region configure_pipeline.

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseExceptionHandlerMiddleware();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

#endregion