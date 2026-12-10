# Bitácora bloque 2 — FIRSTstudent

## Objetivo y alcance

Preparar los bounded contexts Assets, Operations y Shared; implementar los 12 archivos comunes e integrar EF Core, auditoría y nomenclatura con Program.cs. No se implementan entidades ni endpoints todavía. Rama de control: `bloque-2`. Namespace: `FirstStudent.API`; .NET 10; MySQL `first_student`; Scalar. No se cambian las versiones NuGet de la bitácora 1 ni se crea README.md de entrega.

## Punto de partida

Windows: `D:\apli\firstudent\eb8168u202321613.API` (raíz de la solución); dentro, `eb8168u202321613.API` (proyecto que contiene el csproj). En macOS, crear primero el proyecto desde cero con la bitácora 1 o clonar `bloque-1`; configurar User Secrets propios. No se requiere UrbanFood en macOS. Todos los archivos de este bloque están completos abajo. La referencia local revisada es `catch-up-platform-main(1).zip`, carpeta `CatchUpPlatform.API/Shared`. Se conserva el patrón trabajado en UrbanFood, pero no se ha podido comparar con el repositorio local del alumno. El contrato de auditoría del paquete se documenta en https://www.nuget.org/packages/EntityFrameworkCore.CreatedUpdatedDate/8.0.0 y https://github.com/benbristow/EntityFrameworkCore.CreatedUpdatedDate . No se copia el interceptor propio de Catch-up: se usa la biblioteca exigida y un puente de propiedades explícito. No usar ambos interceptores.

## Camino de implementación

Crear estructura → Result → auditoría e identidad → contratos → nomenclatura → AppDbContext → repositorios → Program.cs → compilar/ejecutar → guardar rama.

## Carpetas y archivos

Las siguientes rutas son relativas al proyecto (no a la solución). Se pueden crear con Rider o con los comandos siguientes. No crear archivos C# vacíos: las carpetas futuras llevan `.gitkeep` vacío para que Git las conserve. Eliminar cada `.gitkeep` cuando se añadan archivos reales. Shared se crea con las rutas de los códigos incluidos debajo.

### Windows (PowerShell)

```powershell
cd D:\apli\firstudent\eb8168u202321613.API\eb8168u202321613.API
$folders = @(
    "Assets/Application/Errors",
    "Assets/Application/Services",
    "Assets/Application/Internal/CommandServices",
    "Assets/Domain/Model/Aggregates",
    "Assets/Domain/Model/Commands",
    "Assets/Domain/Repositories",
    "Assets/Infrastructure/Persistence/EFC/Configuration/Extensions",
    "Assets/Infrastructure/Persistence/EFC/Repositories",
    "Assets/Interfaces/REST/Resources",
    "Assets/Interfaces/REST/Transform",
    "Assets/Application/Acl",
    "Assets/Application/Internal/QueryServices",
    "Assets/Domain/Model/Queries",
    "Assets/Domain/Model/ValueObjects",
    "Assets/Interfaces/Acl",
    "Operations/Application/Errors",
    "Operations/Application/Services",
    "Operations/Application/Internal/CommandServices",
    "Operations/Domain/Model/Aggregates",
    "Operations/Domain/Model/Commands",
    "Operations/Domain/Repositories",
    "Operations/Infrastructure/Persistence/EFC/Configuration/Extensions",
    "Operations/Infrastructure/Persistence/EFC/Repositories",
    "Operations/Interfaces/REST/Resources",
    "Operations/Interfaces/REST/Transform",
    "Operations/Application/OutboundServices",
    "Operations/Application/Internal/OutboundServices/Acl",
    "Operations/Domain/Model/Entities",
    "Operations/Infrastructure/Persistence/EFC/Configuration/Seeders"
)
foreach ($folder in $folders) {
    New-Item -ItemType Directory -Path $folder -Force | Out-Null
    if (-not (Test-Path "$folder/.gitkeep")) {
        New-Item -ItemType File -Path "$folder/.gitkeep" | Out-Null
    }
}
```

### macOS (Zsh)

Desde la raíz de la solución creada según bitácora 1:

```zsh
cd eb8168u202321613.API
for folder in \
  "Assets/Application/Errors" \
  "Assets/Application/Services" \
  "Assets/Application/Internal/CommandServices" \
  "Assets/Domain/Model/Aggregates" \
  "Assets/Domain/Model/Commands" \
  "Assets/Domain/Repositories" \
  "Assets/Infrastructure/Persistence/EFC/Configuration/Extensions" \
  "Assets/Infrastructure/Persistence/EFC/Repositories" \
  "Assets/Interfaces/REST/Resources" \
  "Assets/Interfaces/REST/Transform" \
  "Assets/Application/Acl" \
  "Assets/Application/Internal/QueryServices" \
  "Assets/Domain/Model/Queries" \
  "Assets/Domain/Model/ValueObjects" \
  "Assets/Interfaces/Acl" \
  "Operations/Application/Errors" \
  "Operations/Application/Services" \
  "Operations/Application/Internal/CommandServices" \
  "Operations/Domain/Model/Aggregates" \
  "Operations/Domain/Model/Commands" \
  "Operations/Domain/Repositories" \
  "Operations/Infrastructure/Persistence/EFC/Configuration/Extensions" \
  "Operations/Infrastructure/Persistence/EFC/Repositories" \
  "Operations/Interfaces/REST/Resources" \
  "Operations/Interfaces/REST/Transform" \
  "Operations/Application/OutboundServices" \
  "Operations/Application/Internal/OutboundServices/Acl" \
  "Operations/Domain/Model/Entities" \
  "Operations/Infrastructure/Persistence/EFC/Configuration/Seeders"; do
  mkdir -p "$folder"
  touch "$folder/.gitkeep"
done
```

## Código completo

Crear las rutas de Shared indicadas y pegar cada código. En Windows también puedes copiar únicamente los componentes genéricos de UrbanFood, sustituir `UrbanFood.API` por `FirstStudent.API` en esos archivos y contrastar con estos códigos; no copiar el DbContext final, EDeliveryZone ni ninguna referencia de negocio. Los archivos aquí constituyen la variante de referencia para FIRSTstudent. El código de estudiante en remarks es temporal; en bloque 6 colocar nombres y apellidos reales.

### `Shared/Application/Patterns/Result.cs`

Responsabilidad: Result Pattern. Acción: crear o adaptar.

```csharp
namespace FirstStudent.API.Shared.Application.Patterns;

/// <summary>Represents an operation outcome.</summary>
/// <typeparam name="TValue">Success value type.</typeparam>
/// <typeparam name="TError">Error type.</typeparam>
/// <remarks>Author: u202321613.</remarks>
public abstract record Result<TValue, TError>
{
    /// <summary>Successful outcome.</summary>
    /// <param name="Value">Result value.</param>
    public sealed record Success(TValue Value) : Result<TValue, TError>;

    /// <summary>Failed outcome.</summary>
    /// <param name="Error">Operation error.</param>
    public sealed record Failure(TError Error) : Result<TValue, TError>;

    /// <summary>Indicates success.</summary>
    public bool IsSuccess => this is Success;

    /// <summary>Indicates failure.</summary>
    public bool IsFailure => this is Failure;

    /// <summary>Transforms a successful value.</summary>
    /// <typeparam name="TNext">New value type.</typeparam>
    /// <param name="onSuccess">Value transformation.</param>
    /// <returns>The transformed outcome.</returns>
    public Result<TNext, TError> Map<TNext>(Func<TValue, TNext> onSuccess) =>
        this switch
        {
            Success s => new Result<TNext, TError>.Success(onSuccess(s.Value)),
            Failure f => new Result<TNext, TError>.Failure(f.Error),
            _ => throw new InvalidOperationException("Unknown result type.")
        };

    /// <summary>Transforms either outcome into a result.</summary>
    /// <typeparam name="TResult">Return type.</typeparam>
    /// <param name="onSuccess">Success transformation.</param>
    /// <param name="onFailure">Failure transformation.</param>
    /// <returns>The transformed result.</returns>
    public TResult Fold<TResult>(Func<TValue, TResult> onSuccess,
        Func<TError, TResult> onFailure) => this switch
    {
        Success s => onSuccess(s.Value),
        Failure f => onFailure(f.Error),
        _ => throw new InvalidOperationException("Unknown result type.")
    };

    /// <summary>Executes the corresponding outcome action.</summary>
    /// <param name="onSuccess">Success action.</param>
    /// <param name="onFailure">Failure action.</param>
    public void Match(Action<TValue> onSuccess, Action<TError> onFailure)
    {
        if (this is Success s) onSuccess(s.Value);
        else if (this is Failure f) onFailure(f.Error);
    }
}
```

### `Shared/Domain/Model/IAuditableEntity.cs`

Responsabilidad: Contrato de auditoría. Acción: crear o adaptar.

```csharp
namespace FirstStudent.API.Shared.Domain.Model;

/// <summary>Defines common audit timestamps.</summary>
/// <remarks>Author: u202321613.</remarks>
public interface IAuditableEntity
{
    /// <summary>Gets or sets the creation timestamp.</summary>
    DateTimeOffset? CreatedAt { get; set; }

    /// <summary>Gets or sets the last update timestamp.</summary>
    DateTimeOffset? UpdatedAt { get; set; }
}
```

### `Shared/Domain/Model/Aggregates/Internal/AggregateRoot.cs`

Responsabilidad: Identidad y puente a biblioteca de auditoría. Acción: crear o adaptar.

```csharp
using EntityFrameworkCore.CreatedUpdatedDate.Contracts;
using FirstStudent.API.Shared.Domain.Model;

namespace FirstStudent.API.Shared.Domain.Model.Aggregates.Internal;

/// <summary>Provides identity and auditing for aggregate roots.</summary>
/// <remarks>Author: u202321613.</remarks>
public abstract class AggregateRoot : IAuditableEntity, IEntityWithCreatedUpdatedDate
{
    /// <summary>Gets the aggregate identifier.</summary>
    public int Id { get; protected set; }

    /// <inheritdoc />
    public DateTimeOffset? CreatedAt { get; set; }

    /// <inheritdoc />
    public DateTimeOffset? UpdatedAt { get; set; }

    DateTimeOffset? IEntityWithCreatedUpdatedDate.CreatedDate
    {
        get => CreatedAt;
        set => CreatedAt = value;
    }

    DateTimeOffset? IEntityWithCreatedUpdatedDate.UpdatedDate
    {
        get => UpdatedAt;
        set => UpdatedAt = value;
    }
}
```

### `Shared/Domain/Repositories/IBaseRepository.cs`

Responsabilidad: Contrato de repositorio. Acción: crear o adaptar.

```csharp
namespace FirstStudent.API.Shared.Domain.Repositories;

/// <summary>Defines common persistence operations.</summary>
/// <typeparam name="TEntity">Entity type.</typeparam>
/// <remarks>Author: u202321613.</remarks>
public interface IBaseRepository<TEntity> where TEntity : class
{
    /// <summary>Adds an entity to the context.</summary>
    /// <param name="entity">Entity to add.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The asynchronous operation.</returns>
    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);

    /// <summary>Finds an entity by its identifier.</summary>
    /// <param name="id">Entity identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The entity or null.</returns>
    Task<TEntity?> FindByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Updates an entity.</summary>
    /// <param name="entity">Entity to update.</param>
    void Update(TEntity entity);

    /// <summary>Removes an entity.</summary>
    /// <param name="entity">Entity to remove.</param>
    void Remove(TEntity entity);

    /// <summary>Lists entities.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The entity collection.</returns>
    Task<IEnumerable<TEntity>> ListAsync(CancellationToken cancellationToken = default);
}
```

### `Shared/Domain/Repositories/IUnitOfWork.cs`

Responsabilidad: Contrato Unit of Work. Acción: crear o adaptar.

```csharp
namespace FirstStudent.API.Shared.Domain.Repositories;

/// <summary>Defines the persistence coordination contract.</summary>
/// <remarks>Author: u202321613.</remarks>
public interface IUnitOfWork
{
    /// <summary>Saves pending changes.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The asynchronous save operation.</returns>
    Task CompleteAsync(CancellationToken cancellationToken = default);
}
```

### `Shared/Infrastructure/Interfaces/ASP/Configuration/Extensions/StringExtensions.cs`

Responsabilidad: Conversión de rutas. Acción: crear o adaptar.

```csharp
using System.Text.RegularExpressions;

namespace FirstStudent.API.Shared.Infrastructure.Interfaces.ASP.Configuration.Extensions;

/// <summary>Provides REST route naming utilities.</summary>
/// <remarks>Author: u202321613.</remarks>
public static partial class StringExtensions
{
    /// <summary>Converts a name to kebab-case.</summary>
    /// <param name="text">Original name.</param>
    /// <returns>The kebab-case name.</returns>
    public static string ToKebabCase(this string text) =>
        KebabCaseRegex().Replace(text, "-$1").ToLowerInvariant();

    [GeneratedRegex("(?<!^)([A-Z][a-z]|(?<=[a-z])[A-Z])")]
    private static partial Regex KebabCaseRegex();
}
```

### `Shared/Infrastructure/Interfaces/ASP/Configuration/KebabCaseRouteNamingConvention.cs`

Responsabilidad: Convención MVC. Acción: crear o adaptar.

```csharp
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using FirstStudent.API.Shared.Infrastructure.Interfaces.ASP.Configuration.Extensions;

namespace FirstStudent.API.Shared.Infrastructure.Interfaces.ASP.Configuration;

/// <summary>Applies kebab-case to controller route tokens.</summary>
/// <remarks>Author: u202321613.</remarks>
public class KebabCaseRouteNamingConvention : IControllerModelConvention
{
    /// <summary>Transforms controller and action route templates.</summary>
    /// <param name="controller">Controller model.</param>
    public void Apply(ControllerModel controller)
    {
        var name = controller.ControllerName.ToKebabCase();
        foreach (var selector in controller.Selectors)
            ApplyToSelector(selector, name);

        foreach (var selector in controller.Actions.SelectMany(a => a.Selectors))
            ApplyToSelector(selector, name);
    }

    private static void ApplyToSelector(SelectorModel selector, string name)
    {
        if (selector.AttributeRouteModel is { Template: not null } route)
            route.Template = route.Template.Replace("[controller]", name,
                StringComparison.OrdinalIgnoreCase);
    }
}
```

### `Shared/Infrastructure/Persistence/EFC/Configuration/Extensions/StringExtensions.cs`

Responsabilidad: Nombres de base de datos. Acción: crear o adaptar.

```csharp
using Humanizer;

namespace FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;

/// <summary>Provides database naming utilities.</summary>
/// <remarks>Author: u202321613.</remarks>
public static class StringExtensions
{
    /// <summary>Converts a name to snake_case.</summary>
    /// <param name="text">Original name.</param>
    /// <returns>The snake_case name.</returns>
    public static string ToSnakeCase(this string text) => text.Underscore().ToLowerInvariant();

    /// <summary>Pluralizes a table name.</summary>
    /// <param name="text">Original name.</param>
    /// <returns>The plural name.</returns>
    public static string ToPlural(this string text) => text.Pluralize(false);
}
```

### `Shared/Infrastructure/Persistence/EFC/Configuration/Extensions/ModelBuilderExtensions.cs`

Responsabilidad: Convención relacional. Acción: crear o adaptar.

```csharp
using Microsoft.EntityFrameworkCore;

namespace FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;

/// <summary>Provides relational naming conventions.</summary>
/// <remarks>Author: u202321613.</remarks>
public static class ModelBuilderExtensions
{
    /// <summary>Pluralizes tables and converts relational names to snake_case.</summary>
    /// <param name="builder">EF Core model builder.</param>
    public static void UseSnakeCaseNamingConvention(this ModelBuilder builder)
    {
        foreach (var entity in builder.Model.GetEntityTypes())
        {
            var tableName = entity.GetTableName();
            if (!string.IsNullOrEmpty(tableName))
                entity.SetTableName(tableName.ToPlural().ToSnakeCase());

            foreach (var property in entity.GetProperties())
            {
                var name = property.GetColumnName();
                if (!string.IsNullOrEmpty(name))
                    property.SetColumnName(name.ToSnakeCase());
            }

            foreach (var key in entity.GetKeys())
            {
                var name = key.GetName();
                if (!string.IsNullOrEmpty(name)) key.SetName(name.ToSnakeCase());
            }

            foreach (var foreignKey in entity.GetForeignKeys())
            {
                var name = foreignKey.GetConstraintName();
                if (!string.IsNullOrEmpty(name)) foreignKey.SetConstraintName(name.ToSnakeCase());
            }

            foreach (var index in entity.GetIndexes())
            {
                var name = index.GetDatabaseName();
                if (!string.IsNullOrEmpty(name)) index.SetDatabaseName(name.ToSnakeCase());
            }
        }
    }
}
```

### `Shared/Infrastructure/Persistence/EFC/Configuration/AppDbContext.cs`

Responsabilidad: DbContext base. Acción: crear o adaptar.

```csharp
using EntityFrameworkCore.CreatedUpdatedDate.Extensions;
using Microsoft.EntityFrameworkCore;
using FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;

namespace FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Configuration;

/// <summary>Represents the application database context.</summary>
/// <param name="options">Database context options.</param>
/// <remarks>Author: u202321613.</remarks>
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    /// <inheritdoc />
    protected override void OnConfiguring(DbContextOptionsBuilder builder)
    {
        base.OnConfiguring(builder);
        builder.AddCreatedUpdatedInterceptor();
    }

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.UseSnakeCaseNamingConvention();
    }
}
```

### `Shared/Infrastructure/Persistence/EFC/Repositories/BaseRepository.cs`

Responsabilidad: Repositorio genérico. Acción: crear o adaptar.

```csharp
using Microsoft.EntityFrameworkCore;
using FirstStudent.API.Shared.Domain.Repositories;
using FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Configuration;

namespace FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Repositories;

/// <summary>Implements common EF Core persistence operations.</summary>
/// <typeparam name="TEntity">Entity type.</typeparam>
/// <param name="context">Database context.</param>
/// <remarks>Author: u202321613.</remarks>
public class BaseRepository<TEntity>(AppDbContext context) : IBaseRepository<TEntity>
    where TEntity : class
{
    /// <summary>Database context available to derived repositories.</summary>
    protected readonly AppDbContext Context = context;

    /// <inheritdoc />
    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        await Context.Set<TEntity>().AddAsync(entity, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<TEntity?> FindByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await Context.Set<TEntity>().FindAsync([id], cancellationToken);

    /// <inheritdoc />
    public void Update(TEntity entity) => Context.Set<TEntity>().Update(entity);

    /// <inheritdoc />
    public void Remove(TEntity entity) => Context.Set<TEntity>().Remove(entity);

    /// <inheritdoc />
    public async Task<IEnumerable<TEntity>> ListAsync(CancellationToken cancellationToken = default) =>
        await Context.Set<TEntity>().ToListAsync(cancellationToken);
}
```

### `Shared/Infrastructure/Persistence/EFC/Repositories/UnitOfWork.cs`

Responsabilidad: Unit of Work. Acción: crear o adaptar.

```csharp
using FirstStudent.API.Shared.Domain.Repositories;
using FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Configuration;

namespace FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Repositories;

/// <summary>Persists pending changes through the shared context.</summary>
/// <param name="context">Database context.</param>
/// <remarks>Author: u202321613.</remarks>
public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    /// <inheritdoc />
    public async Task CompleteAsync(CancellationToken cancellationToken = default)
    {
        await context.SaveChangesAsync(cancellationToken);
    }
}
```

### `Program.cs`

Responsabilidad: Registro y arranque. Acción: reemplazar.

```csharp
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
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
});

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

var app = builder.Build();
app.UseExceptionHandler();
app.MapOpenApi();
app.MapScalarApiReference();
app.UseHttpsRedirection();
app.MapControllers();
app.Run();
```

## Cambios en Program.cs respecto al bloque 1

- Añadir `using Microsoft.EntityFrameworkCore;` y cuatro imports de Shared.
- Reemplazar `AddControllers()` por su variante con `KebabCaseRouteNamingConvention`.
- Añadir `AddDbContext<AppDbContext>` con `UseMySQL(connectionString)` y `EnableDetailedErrors()`.
- Añadir `AddScoped<IUnitOfWork, UnitOfWork>()`.
- Conservar la validación de DefaultConnection, OpenAPI, Scalar, ProblemDetails, HTTPS y MapControllers.
- No añadir `EnsureCreatedAsync`, seeding, repositorios específicos ni servicios de negocio hasta los bloques correspondientes.

## Comprobación

Desde la carpeta del csproj, en Windows PowerShell o macOS Zsh:

```sh
dotnet restore
dotnet build
dotnet run --launch-profile http
```

Usar el puerto HTTP indicado en consola. Abrir `/scalar/v1` y `/openapi/v1.json`. Esperado: aplicación iniciada, OpenAPI accesible y `paths` vacío. En macOS puede usarse `open http://localhost:PUERTO/scalar/v1` reemplazando PUERTO. En Windows, `Start-Process "http://localhost:PUERTO/scalar/v1"`. Si aparece NETSDK1045, comprobar `dotnet --list-sdks`. Si no encuentra DefaultConnection, comprobar entorno Development y UserSecretsId y volver a configurar el secreto según bloque 1. No imprimir la contraseña. Si aparece CS0246, verificar namespace y nombre de archivo, y confirmar que el paquete de auditoría 8.0.0 está restaurado. Si aparece CS0101, comprobar que no se duplicó una clase al copiar Shared. Si Rider muestra Controllers vacío, puede eliminarse sin consecuencias. Si hay un problema de HTTPS, usar el perfil http ya probado.

No hay tablas, no se ejecuta una consulta MySQL y no se ha probado la auditoría efectiva ni los nombres de tabla; eso se verifica cuando exista el modelo real (bloques 3 y 4). No hay compilación realizada desde este documento; requiere comprobación local.

## Reutilización

Result, interfaces, BaseRepository, UnitOfWork, convención de rutas, utilidades de strings: reutilizables cambiando namespace. AggregateRoot e IAuditableEntity: reutilizables cuando se requieren ID entero y auditoría con el mismo paquete. AppDbContext: adaptar configuraciones de cada bounded context y conversiones de fechas. La convención de nombres se plantea para las entidades independientes de estos ejercicios; revisar modelos con owned entities, tablas compartidas o nombres personalizados. Program.cs: adaptar registros y esquema mediante User Secrets, no copiar credenciales ni ID de secretos de otro proyecto.

## GitHub (Windows y macOS)

Guardar este archivo como `bitácora bloque 2.md` en la raíz de la solución (junto al .sln o .slnx). Conservar bitácora 1. Verificar primero que se esté en main del repositorio de FIRSTstudent, no UrbanFood. Tras comprobar el bloque, volver a raíz de solución y ejecutar:

```sh
git status
git add .
git --no-pager diff --cached --stat
git --no-pager diff --cached --check
git --no-pager diff --cached
```

Revisar que no se incluyan credenciales. Luego:

```sh
git commit -m "feat: prepare bounded contexts and shared infrastructure"
git push origin main
git branch bloque-2
git push origin bloque-2
git branch -avv
git status
```

No actualizar `bloque-1`; es una fotografía del primer punto de control. No crear una rama con espacios. Si `bloque-2` ya existe, verificar su commit antes de modificarla. Mantenerse en main. No crear el README de entrega hasta bloque 6.

## Cierre

Pendiente de confirmación local: compilación, ejecución, OpenAPI y Scalar. Siguiente bloque: Bus, Student, Assignment, Value Objects, repositorios específicos, Fluent API y StudentSeeder. No implementar esos elementos antes del punto de control.
