using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using FirstStudent.API.Shared.Domain.Repositories;
using FirstStudent.API.Shared.Infrastructure.Interfaces.ASP.Configuration;
using FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRouting(options =>
    options.LowercaseUrls = true);

builder.Services.AddControllers(options =>
{
    options.Conventions.Add(
        new KebabCaseRouteNamingConvention());
});

builder.Services.AddProblemDetails();

builder.Services.AddOpenApi();

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Database connection string is not configured.");
}

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseMySQL(connectionString);

    options.EnableDetailedErrors();
});

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

var app = builder.Build();

app.UseExceptionHandler();

app.MapOpenApi();

app.MapScalarApiReference();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();