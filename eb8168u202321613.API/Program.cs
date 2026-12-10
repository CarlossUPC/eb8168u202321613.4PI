using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using FirstStudent.API.Assets.Application.Acl;
using FirstStudent.API.Assets.Application.Internal.CommandServices;
using FirstStudent.API.Assets.Application.Internal.QueryServices;
using FirstStudent.API.Assets.Application.Services;
using FirstStudent.API.Assets.Domain.Repositories;
using FirstStudent.API.Assets.Infrastructure.Persistence.EFC.Repositories;
using FirstStudent.API.Assets.Interfaces.Acl;
using FirstStudent.API.Operations.Application.Internal.CommandServices;
using FirstStudent.API.Operations.Application.Internal.OutboundServices.Acl;
using FirstStudent.API.Operations.Application.OutboundServices;
using FirstStudent.API.Operations.Application.Services;
using FirstStudent.API.Operations.Domain.Repositories;
using FirstStudent.API.Operations.Infrastructure.Persistence.EFC.Configuration.Seeders;
using FirstStudent.API.Operations.Infrastructure.Persistence.EFC.Repositories;
using FirstStudent.API.Shared.Domain.Repositories;
using FirstStudent.API.Shared.Infrastructure.Interfaces.ASP.Configuration;
using FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRouting(options => options.LowercaseUrls = true);

builder.Services.AddControllers(options =>
{
    options.Conventions.Add(new KebabCaseRouteNamingConvention());
});

builder.Services.AddProblemDetails();

builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Database connection string is not configured.");
}

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseMySQL(connectionString);

    options.EnableDetailedErrors();

    options.UseSeeding((context, _) => StudentSeeder.Seed(context));

    options.UseAsyncSeeding(async (context, _, cancellationToken) =>
        await StudentSeeder.SeedAsync(context, cancellationToken));
});

// Shared bounded context.
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Assets bounded context.
builder.Services.AddScoped<IBusRepository, BusRepository>();
builder.Services.AddScoped<IBusCommandService, BusCommandService>();
builder.Services.AddScoped<IBusQueryService, BusQueryService>();
builder.Services.AddScoped<IAssetsContextFacade, AssetsContextFacade>();

// Operations bounded context.
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IAssignmentRepository, AssignmentRepository>();
builder.Services.AddScoped<IExternalAssetsService, ExternalAssetsService>();
builder.Services.AddScoped<IAssignmentCommandService, AssignmentCommandService>();

var app = builder.Build();

// Initialize the database and seed the required students.
await using (var scope = app.Services.CreateAsyncScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    await context.Database.EnsureCreatedAsync();
}

app.UseExceptionHandler();

app.MapOpenApi();

app.MapScalarApiReference();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();