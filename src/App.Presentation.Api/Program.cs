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
builder.Services.AddFramework(configuration =>
{
    configuration.AssemblyNamesForLoad = ["App.Framework", "App.Core", "App.Infrastructures", "App.Presentation"];
    configuration.AddApplicationServices(options => 
    {
        options.AddCommandPipe<NormalizerPipe>()
            .AddCommandPipe<ValidationPipe>()
            .AddCommandPipe<UnitOfWorkPipe>();
    });

    configuration.SetInternalErrorDefaultMessage("خطایی رخ داده است.")
        .SetNotFoundErrorDefaultMessage("اطلاعات مورد نظر شما وجود ندارد یا ممکن است حذف شده باشد.")
        .SetBadRequestErrorDefaultMessage("پارامترهای ورودی اشتباه است.")
        .SetUnauthorizedErrorDefaultMessage("شما دسترسی کافی برای انجام این عملیات را ندارید.")
        .SetUnprocessableEntityErrorDefaultMessage("اطلاعات وارد شده صحیح نیست.")
        .SetConflictErrorDefaultMessage("اطلاعات مشابه وجود دارد.")
        .SetConcurrencyErrorDefaultMessage("اطلاعات توسط کاربر دیگری تغییر کرده است. دوباره تلاش کنید.")
        .SetDefaulMessage(FieldConflictExceptions.MessageKey, "{0} دیگری با همین {1} وجود دارد.");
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

app.UseExceptionHandlingMiddleware();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

#endregion