using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Configure lowercase URLs.
builder.Services.AddRouting(options =>
{
    options.LowercaseUrls = true;
});

// Configure REST controllers.
builder.Services.AddControllers();

// Configure exception handling.
builder.Services.AddProblemDetails();

// Configure OpenAPI.
builder.Services.AddOpenApi();

// Validate database configuration.
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Database connection string is not configured.");
}

var app = builder.Build();

// Configure exception handling middleware.
app.UseExceptionHandler();

// Configure OpenAPI and Scalar.
app.MapOpenApi();
app.MapScalarApiReference();

// Configure HTTPS redirection.
app.UseHttpsRedirection();

// Map REST controllers.
app.MapControllers();

app.Run();