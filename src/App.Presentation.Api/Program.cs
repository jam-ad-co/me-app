using App.Core;
using App.Core.ApplicationsServices;
using App.Framework;
using App.Framework.ApplicationServices;
using App.Framework.ApplicationServices.Pipeline;
using App.Framework.ApplicationServices.Pipes;
using App.Framework.Domain.DomainEvents;
using App.Framework.Domain.Uow;
using App.Framework.EntityFrameworkCore.Interceptors;
using App.Framework.EntityFrameworkCore.Uow;
using App.Infrastructures.Persistence;
using App.Infrastructures.Persistence.Interceptors;
using App.Presentation.Api.Middlewares;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

#region configure_service

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ApplicationRequestContext>();

builder.Services.AddScoped<IPipelineContextFactory, ApplicationPipelineContextFactory>();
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
builder.Services.AddScoped<NumberVersionValueGeneratorInterceptor>();
builder.Services.AddScoped<AuditSaveChangesInterceptor>();
builder.Services.AddDbContext<ApplicationDbContext>((sp, options) =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default"))
        .AddInterceptors(sp.GetRequiredService<TransactionalDomainEventPublisherInterceptor>())
        .AddInterceptors(sp.GetRequiredService<NumberVersionValueGeneratorInterceptor>())
        .AddInterceptors(sp.GetRequiredService<AuditSaveChangesInterceptor>());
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
app.Use(async (context, next) =>
{
    // Set a fake ClaimsPrincipal with a sample identity
    var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, "SampleUser"),
        new Claim(ClaimTypes.Role, "Admin")
    };
    var identity = new ClaimsIdentity(claims, "Custom");
    context.User = new ClaimsPrincipal(identity);

    // Add X-FinancialPeriodId with a short value to HttpContext.Items
    context.Items["X-FinancialPeriodId"] = (short)1;

    var applicationRequestContext = context.RequestServices.GetRequiredService<ApplicationRequestContext>();
    applicationRequestContext.FinancialPeriodId = 1;
    applicationRequestContext.UserId = 1;

    await next();
});
app.MapControllers();

app.Run();

#endregion