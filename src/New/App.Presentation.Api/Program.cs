using App.Core.ApplicationServices.Abstractions;
using App.Core.Domain.Core.Identity;
using App.Framework;
using App.Framework.ApplicationServices;
using App.Framework.ApplicationServices.Pipeline;
using App.Framework.ApplicationServices.Pipes;
using App.Framework.Domain.DomainEvents;
using App.Framework.Domain.Uow;
using App.Framework.EntityFrameworkCore.Interceptors;
using App.Framework.EntityFrameworkCore.Uow;
using App.Infrastructures.Persistence;
using App.Infrastructures.Persistence.Entities.Core.Identity;
using App.Infrastructures.Persistence.Interceptors;
using App.Presentation.Api.Middlewares;
using App.Shared;
using App.Shared.ApplicationsServices;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

#region configure_service

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ApplicationRequestContext>();

builder.Services.AddScoped<IPipelineContextFactory, ApplicationPipelineContextFactory>();
builder.Services.AddScoped<IUnitOfWork, EFCoreUnitOfWork<WriteDbContext>>();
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
builder.Services.AddScoped<VersionableEntitySaveChangesInterceptor>();
builder.Services.AddScoped<AuditableEntitySaveChangesInterceptor>();
builder.Services.AddScoped<ProcessableEntitySaveChangesInterceptor>();
builder.Services.AddDbContext<WriteDbContext>((sp, options) =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default"))
        .AddInterceptors(sp.GetRequiredService<TransactionalDomainEventPublisherInterceptor>())
        .AddInterceptors(sp.GetRequiredService<VersionableEntitySaveChangesInterceptor>())
        .AddInterceptors(sp.GetRequiredService<AuditableEntitySaveChangesInterceptor>())
        .AddInterceptors(sp.GetRequiredService<ProcessableEntitySaveChangesInterceptor>());
});

builder.Services.AddDbContext<ReadDbContext>((sp, options) =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
});
builder.Services.AddScoped<IReadDbContext, ReadDbContext>();

builder.Services.AddIdentity<User, Role>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;

    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(10);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;

    options.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<WriteDbContext>()
.AddErrorDescriber<PersianIdentityErrorDescriber>()
.AddDefaultTokenProviders();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Secret"])
        ),
        ClockSkew = TimeSpan.Zero
    };
});

#endregion

var app = builder.Build();

#region configure_pipeline

app.MapOpenApi();

if (app.Environment.IsDevelopment())
{
    app.MapScalarApiReference("docs");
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

    // Add X-FiscalPeriodId with a short value to HttpContext.Items
    context.Items["X-FiscalPeriodId"] = (short)1;

    var applicationRequestContext = context.RequestServices.GetRequiredService<ApplicationRequestContext>();
    applicationRequestContext.FiscalPeriodId = 1;
    applicationRequestContext.UserId = 1;

    await next();
});
app.MapControllers();

app.Run();

#endregion



//using Scalar.AspNetCore;

//var builder = WebApplication.CreateBuilder();

//builder.Services.AddOpenApi();

//var app = builder.Build();

//app.MapOpenApi();
//app.MapScalarApiReference("/docs");

//app.MapGet("/", () => "Hello world!");

//app.Run();
