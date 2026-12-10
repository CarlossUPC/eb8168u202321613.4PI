# Bitácora bloque 4 — FIRSTstudent

**POST y GET de Buses | Assets | NRC 8168 | u202321613 | .NET 10**

## 1. Objetivo y alcance

Completar el primer endpoint del enunciado `apps-web-2.pdf`, páginas impresas 3–4: POST `/api/v1/buses` (201), GET `/api/v1/buses/{id}` (200 si existe), respuesta con id, vehiclePlate, fuelTankType, districtId y totalSeats, sin auditoría. Reglas: placa única con tres letras mayúsculas, guion y cuatro dígitos; tanque A/B/C/D; distrito 1–3; 20–40 asientos. Tiempo objetivo: 30 minutos. El enunciado histórico usa .NET 9; la práctica usa .NET 10 y Scalar. 400/404/409 son decisiones de diseño REST. No se agregan GET colección, PUT, DELETE ni Assignments en este bloque.

## 2. Prerrequisitos, estructura y orden

Aplicar primero las bitácoras 1, 2 y 3 en orden. No se necesita UrbanFood ni archivos previamente guardados en una Mac. Se conservan los siete NuGet, los secretos locales, Shared, los modelos y repositorios de bloque 3. El patrón Result/Assembler se adapta de Catch-up (News); no se incorpora su localización porque no se pide. Todos los archivos son relativos al directorio del proyecto que contiene el .csproj, no a la raíz de la solución. Crear los 13 archivos de Assets enumerados a continuación y modificar Program.cs; no duplicar clases. Eliminar .gitkeep solo si la carpeta ya contiene archivos reales.

Windows (PowerShell):
```powershell
cd D:\apli\firstudent\eb8168u202321613.API\eb8168u202321613.API
Get-ChildItem *.csproj
dotnet --version
```
macOS (Zsh; suponiendo que se eligió ~/apli/firstudent al crear la solución con la bitácora 1):
```zsh
cd ~/apli/firstudent/eb8168u202321613.API/eb8168u202321613.API
ls *.csproj
dotnet --version
```
Si elegiste otra ruta, usa esa ruta. Verificar SDK 10 y que la aplicación anterior esté detenida. Los pasos de código son iguales en ambos SO; crear archivos con Rider (New > Class / File, según corresponda). No volver a inicializar User Secrets si ya existe ni cambiar `first_student`.

Orden: Commands y Queries → Errors → interfaces Services → implementaciones → Resources → Assemblers → Controller → DI → pruebas. Flujo POST real: Controller → Resource → Command Assembler → Command Service → Domain/Repository → UnitOfWork → Result → ActionResult Assembler. Flujo GET: Controller → Query → QueryService → Repository → Resource Assembler.

## 3. Código completo

### Paso 1. `Assets/Domain/Model/Commands/CreateBusCommand.cs`

**Acción:** Crear. Record: transporta los datos de creación sin depender de HTTP.

```csharp
namespace FirstStudent.API.Assets.Domain.Model.Commands;

/// <summary>Represents a bus registration command.</summary>
/// <param name="VehiclePlate">The vehicle plate.</param>
/// <param name="FuelTankType">The requested fuel tank type.</param>
/// <param name="DistrictId">The district identifier.</param>
/// <param name="TotalSeats">The seating capacity.</param>
/// <remarks>Author: u202321613.</remarks>
public record CreateBusCommand(
    string VehiclePlate,
    string FuelTankType,
    int DistrictId,
    int TotalSeats);
```

### Paso 2. `Assets/Domain/Model/Queries/GetBusByIdQuery.cs`

**Acción:** Crear. Record: representa una consulta por identificador.

```csharp
namespace FirstStudent.API.Assets.Domain.Model.Queries;

/// <summary>Represents a query to retrieve a bus.</summary>
/// <param name="BusId">The bus identifier.</param>
/// <remarks>Author: u202321613.</remarks>
public record GetBusByIdQuery(int BusId);
```

### Paso 3. `Assets/Application/Errors/CreateBusError.cs`

**Acción:** Crear. Enum: representa fallos esperados de registro.

```csharp
namespace FirstStudent.API.Assets.Application.Errors;

/// <summary>Defines expected bus registration errors.</summary>
/// <remarks>Author: u202321613.</remarks>
public enum CreateBusError
{
    /// <summary>The vehicle plate is invalid.</summary>
    InvalidVehiclePlate,
    /// <summary>The plate is already registered.</summary>
    DuplicateVehiclePlate,
    /// <summary>The fuel tank type is invalid.</summary>
    InvalidFuelTankType,
    /// <summary>The district identifier is invalid.</summary>
    InvalidDistrictId,
    /// <summary>The seating capacity is invalid.</summary>
    InvalidTotalSeats
}
```

### Paso 4. `Assets/Application/Services/IBusCommandService.cs`

**Acción:** Crear. Interface: contrato de creación.

```csharp
using FirstStudent.API.Assets.Application.Errors;
using FirstStudent.API.Assets.Domain.Model.Aggregates;
using FirstStudent.API.Assets.Domain.Model.Commands;
using FirstStudent.API.Shared.Application.Patterns;

namespace FirstStudent.API.Assets.Application.Services;

/// <summary>Defines bus command operations.</summary>
/// <remarks>Author: u202321613.</remarks>
public interface IBusCommandService
{
    /// <summary>Handles a bus registration command.</summary>
    /// <param name="command">The registration command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The registered bus or an expected error.</returns>
    Task<Result<Bus, CreateBusError>> Handle(
        CreateBusCommand command,
        CancellationToken cancellationToken = default);
}
```

### Paso 5. `Assets/Application/Services/IBusQueryService.cs`

**Acción:** Crear. Interface: contrato de consulta, reutilizable por ACL en bloque 5.

```csharp
using FirstStudent.API.Assets.Domain.Model.Aggregates;
using FirstStudent.API.Assets.Domain.Model.Queries;

namespace FirstStudent.API.Assets.Application.Services;

/// <summary>Defines bus query operations.</summary>
/// <remarks>Author: u202321613.</remarks>
public interface IBusQueryService
{
    /// <summary>Retrieves a bus by its identifier.</summary>
    /// <param name="query">The bus query.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The bus or null if not found.</returns>
    Task<Bus?> Handle(
        GetBusByIdQuery query,
        CancellationToken cancellationToken = default);
}
```

### Paso 6. `Assets/Application/Internal/CommandServices/BusCommandService.cs`

**Acción:** Crear. Class: valida datos, comprueba unicidad y persiste el agregado.

```csharp
using Microsoft.EntityFrameworkCore;
using MySql.Data.MySqlClient;
using FirstStudent.API.Assets.Application.Errors;
using FirstStudent.API.Assets.Application.Services;
using FirstStudent.API.Assets.Domain.Model.Aggregates;
using FirstStudent.API.Assets.Domain.Model.Commands;
using FirstStudent.API.Assets.Domain.Model.ValueObjects;
using FirstStudent.API.Assets.Domain.Repositories;
using FirstStudent.API.Shared.Application.Patterns;
using FirstStudent.API.Shared.Domain.Repositories;

namespace FirstStudent.API.Assets.Application.Internal.CommandServices;

/// <summary>Handles bus registration and uniqueness rules.</summary>
/// <param name="busRepository">The bus repository.</param>
/// <param name="unitOfWork">The persistence coordinator.</param>
/// <remarks>Author: u202321613.</remarks>
public class BusCommandService(
    IBusRepository busRepository,
    IUnitOfWork unitOfWork) : IBusCommandService
{
    /// <inheritdoc />
    public async Task<Result<Bus, CreateBusError>> Handle(
        CreateBusCommand command,
        CancellationToken cancellationToken = default)
    {
        VehiclePlate plate;
        try
        {
            plate = new VehiclePlate(command.VehiclePlate);
        }
        catch (ArgumentException)
        {
            return new Result<Bus, CreateBusError>.Failure(
                CreateBusError.InvalidVehiclePlate);
        }

        if (!Enum.TryParse<EFuelTankType>(
                command.FuelTankType, false, out var tank) ||
            !Enum.IsDefined(tank) || tank.ToString() != command.FuelTankType)
            return new Result<Bus, CreateBusError>.Failure(
                CreateBusError.InvalidFuelTankType);

        if (command.DistrictId is < 1 or > 3)
            return new Result<Bus, CreateBusError>.Failure(
                CreateBusError.InvalidDistrictId);

        if (command.TotalSeats is < 20 or > 40)
            return new Result<Bus, CreateBusError>.Failure(
                CreateBusError.InvalidTotalSeats);

        if (await busRepository.ExistsByVehiclePlateAsync(
                plate, cancellationToken))
            return new Result<Bus, CreateBusError>.Failure(
                CreateBusError.DuplicateVehiclePlate);

        var bus = new Bus(plate, tank,
            command.DistrictId, command.TotalSeats);

        try
        {
            await busRepository.AddAsync(bus, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
            when (IsDuplicateKeyViolation(exception))
        {
            return new Result<Bus, CreateBusError>.Failure(
                CreateBusError.DuplicateVehiclePlate);
        }

        return new Result<Bus, CreateBusError>.Success(bus);
    }

    private static bool IsDuplicateKeyViolation(Exception exception)
    {
        for (Exception? current = exception; current is not null;
             current = current.InnerException)
        {
            if (current is MySqlException { Number: 1062 })
                return true;
        }
        return false;
    }
}
```

### Paso 7. `Assets/Application/Internal/QueryServices/BusQueryService.cs`

**Acción:** Crear. Class: consulta el repositorio existente.

```csharp
using FirstStudent.API.Assets.Application.Services;
using FirstStudent.API.Assets.Domain.Model.Aggregates;
using FirstStudent.API.Assets.Domain.Model.Queries;
using FirstStudent.API.Assets.Domain.Repositories;

namespace FirstStudent.API.Assets.Application.Internal.QueryServices;

/// <summary>Handles bus retrieval queries.</summary>
/// <param name="busRepository">The bus repository.</param>
/// <remarks>Author: u202321613.</remarks>
public class BusQueryService(IBusRepository busRepository)
    : IBusQueryService
{
    /// <inheritdoc />
    public Task<Bus?> Handle(
        GetBusByIdQuery query,
        CancellationToken cancellationToken = default) =>
        busRepository.FindByIdAsync(query.BusId, cancellationToken);
}
```

### Paso 8. `Assets/Interfaces/REST/Resources/CreateBusResource.cs`

**Acción:** Crear. Record: define el request y valida campos obligatorios y rangos.

```csharp
using System.ComponentModel.DataAnnotations;

namespace FirstStudent.API.Assets.Interfaces.REST.Resources;

/// <summary>Represents the data required to register a bus.</summary>
/// <remarks>Author: u202321613.</remarks>
public record CreateBusResource
{
    /// <summary>Gets the vehicle plate.</summary>
    [Required]
    public string VehiclePlate { get; init; } = string.Empty;

    /// <summary>Gets the fuel tank type.</summary>
    [Required]
    public string FuelTankType { get; init; } = string.Empty;

    /// <summary>Gets the district identifier.</summary>
    [Range(1, 3)]
    public int DistrictId { get; init; }

    /// <summary>Gets the seating capacity.</summary>
    [Range(20, 40)]
    public int TotalSeats { get; init; }
}
```

### Paso 9. `Assets/Interfaces/REST/Resources/BusResource.cs`

**Acción:** Crear. Record: define el response sin auditoría.

```csharp
namespace FirstStudent.API.Assets.Interfaces.REST.Resources;

/// <summary>Represents public bus information.</summary>
/// <param name="Id">The bus identifier.</param>
/// <param name="VehiclePlate">The vehicle plate.</param>
/// <param name="FuelTankType">The fuel tank type.</param>
/// <param name="DistrictId">The district identifier.</param>
/// <param name="TotalSeats">The seating capacity.</param>
/// <remarks>Author: u202321613.</remarks>
public record BusResource(
    int Id,
    string VehiclePlate,
    string FuelTankType,
    int DistrictId,
    int TotalSeats);
```

### Paso 10. `Assets/Interfaces/REST/Transform/CreateBusCommandFromResourceAssembler.cs`

**Acción:** Crear. Static class: transforma Resource en Command.

```csharp
using FirstStudent.API.Assets.Domain.Model.Commands;
using FirstStudent.API.Assets.Interfaces.REST.Resources;

namespace FirstStudent.API.Assets.Interfaces.REST.Transform;

/// <summary>Assembles bus registration commands.</summary>
/// <remarks>Author: u202321613.</remarks>
public static class CreateBusCommandFromResourceAssembler
{
    /// <summary>Transforms a resource into a command.</summary>
    /// <param name="resource">The registration resource.</param>
    /// <returns>The registration command.</returns>
    public static CreateBusCommand ToCommandFromResource(
        CreateBusResource resource) => new(
        resource.VehiclePlate,
        resource.FuelTankType,
        resource.DistrictId,
        resource.TotalSeats);
}
```

### Paso 11. `Assets/Interfaces/REST/Transform/BusResourceFromEntityAssembler.cs`

**Acción:** Crear. Static class: transforma Bus a BusResource.

```csharp
using FirstStudent.API.Assets.Domain.Model.Aggregates;
using FirstStudent.API.Assets.Interfaces.REST.Resources;

namespace FirstStudent.API.Assets.Interfaces.REST.Transform;

/// <summary>Assembles bus response resources.</summary>
/// <remarks>Author: u202321613.</remarks>
public static class BusResourceFromEntityAssembler
{
    /// <summary>Transforms a bus into a response resource.</summary>
    /// <param name="entity">The bus aggregate.</param>
    /// <returns>The corresponding resource.</returns>
    public static BusResource ToResourceFromEntity(Bus entity) => new(
        entity.Id,
        entity.VehiclePlate.Value,
        entity.FuelTankType.ToString(),
        entity.DistrictId,
        entity.TotalSeats);
}
```

### Paso 12. `Assets/Interfaces/REST/Transform/ActionResultFromCreateBusResultAssembler.cs`

**Acción:** Crear. Static class: convierte Result en códigos y cuerpos HTTP.

```csharp
using Microsoft.AspNetCore.Mvc;
using FirstStudent.API.Assets.Application.Errors;
using FirstStudent.API.Assets.Domain.Model.Aggregates;
using FirstStudent.API.Shared.Application.Patterns;

namespace FirstStudent.API.Assets.Interfaces.REST.Transform;

/// <summary>Assembles HTTP responses from bus registration outcomes.</summary>
/// <remarks>Author: u202321613.</remarks>
public static class ActionResultFromCreateBusResultAssembler
{
    /// <summary>Maps a registration outcome to an HTTP response.</summary>
    /// <param name="result">The application result.</param>
    /// <param name="controller">The REST controller.</param>
    /// <param name="getActionName">The action for the Location header.</param>
    /// <returns>The HTTP action result.</returns>
    public static ActionResult ToActionResultFromCreateBusResult(
        Result<Bus, CreateBusError> result,
        ControllerBase controller,
        string getActionName) => result switch
    {
        Result<Bus, CreateBusError>.Success success =>
            controller.CreatedAtAction(getActionName,
                new { id = success.Value.Id },
                BusResourceFromEntityAssembler.ToResourceFromEntity(success.Value)),

        Result<Bus, CreateBusError>.Failure failure => failure.Error switch
        {
            CreateBusError.InvalidVehiclePlate => controller.Problem(
                statusCode: 400, detail: "Vehicle plate must match ABC-1234."),
            CreateBusError.DuplicateVehiclePlate => controller.Problem(
                statusCode: 409, detail: "The vehicle plate is already registered."),
            CreateBusError.InvalidFuelTankType => controller.Problem(
                statusCode: 400, detail: "Fuel tank type must be A, B, C or D."),
            CreateBusError.InvalidDistrictId => controller.Problem(
                statusCode: 400, detail: "District identifier must be 1, 2 or 3."),
            CreateBusError.InvalidTotalSeats => controller.Problem(
                statusCode: 400, detail: "Total seats must be between 20 and 40."),
            _ => controller.Problem(statusCode: 500,
                detail: "An unexpected error occurred.")
        },
        _ => controller.Problem(statusCode: 500,
            detail: "An unexpected error occurred.")
    };
}
```

### Paso 13. `Assets/Interfaces/REST/BusesController.cs`

**Acción:** Crear. Controller: expone POST y GET por ID.

```csharp
using Microsoft.AspNetCore.Mvc;
using FirstStudent.API.Assets.Application.Services;
using FirstStudent.API.Assets.Domain.Model.Queries;
using FirstStudent.API.Assets.Interfaces.REST.Resources;
using FirstStudent.API.Assets.Interfaces.REST.Transform;

namespace FirstStudent.API.Assets.Interfaces.REST;

/// <summary>Exposes bus registration and retrieval operations.</summary>
/// <param name="busCommandService">The bus command service.</param>
/// <param name="busQueryService">The bus query service.</param>
/// <remarks>Author: u202321613.</remarks>
[ApiController]
[Route("api/v1/[controller]")]
public class BusesController(
    IBusCommandService busCommandService,
    IBusQueryService busQueryService) : ControllerBase
{
    /// <summary>Registers a new bus.</summary>
    /// <param name="resource">The registration data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The registered bus or an HTTP error.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(BusResource), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateBus(
        [FromBody] CreateBusResource resource,
        CancellationToken cancellationToken)
    {
        var command = CreateBusCommandFromResourceAssembler
            .ToCommandFromResource(resource);
        var result = await busCommandService.Handle(command, cancellationToken);

        return ActionResultFromCreateBusResultAssembler
            .ToActionResultFromCreateBusResult(result, this, nameof(GetBusById));
    }

    /// <summary>Retrieves a bus by its identifier.</summary>
    /// <param name="id">The bus identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The bus or an HTTP error.</returns>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(BusResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetBusById(
        [FromRoute] int id,
        CancellationToken cancellationToken)
    {
        if (id <= 0)
            return Problem(statusCode: 400, detail: "Bus identifier must be positive.");

        var bus = await busQueryService.Handle(
            new GetBusByIdQuery(id), cancellationToken);

        if (bus is null)
            return Problem(statusCode: 404, detail: "The requested bus was not found.");

        return Ok(BusResourceFromEntityAssembler.ToResourceFromEntity(bus));
    }
}
```

### Paso 14. `Program.cs`

**Acción:** Modificar. Entry point: modificar, mantener el bloque 3 y registrar los dos servicios.

```csharp
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using FirstStudent.API.Assets.Application.Internal.CommandServices;
using FirstStudent.API.Assets.Application.Internal.QueryServices;
using FirstStudent.API.Assets.Application.Services;
using FirstStudent.API.Assets.Domain.Repositories;
using FirstStudent.API.Assets.Infrastructure.Persistence.EFC.Repositories;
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

// Operations bounded context.
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IAssignmentRepository, AssignmentRepository>();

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
```

## 4. Cambios de Program.cs frente al bloque 3

Agregar los imports:
```csharp
using FirstStudent.API.Assets.Application.Internal.CommandServices;
using FirstStudent.API.Assets.Application.Internal.QueryServices;
using FirstStudent.API.Assets.Application.Services;
```
Agregar después de registrar IBusRepository:
```csharp
builder.Services.AddScoped<IBusCommandService, BusCommandService>();
builder.Services.AddScoped<IBusQueryService, BusQueryService>();
```
No eliminar configuración de User Secrets, AddDbContext, UseSeeding/UseAsyncSeeding, EnsureCreatedAsync, UnitOfWork, los demás repositorios ni OpenAPI/Scalar. Se mantiene el modelo relacional y no hay migraciones nuevas. Los servicios se crean por solicitud y reutilizan los repositorios registrados.

## 5. Puntos de control (Windows y macOS)

Tras pasos 1–7: `dotnet build`. Tras pasos 8–13: `dotnet build`. Tras Program.cs:
```sh
dotnet restore
dotnet build
dotnet run --launch-profile http
```
Ejecutar desde la carpeta del .csproj. Esperar compilación sin errores y abrir `http://localhost:PUERTO/scalar/v1` y `/openapi/v1.json` usando el puerto de la consola. Se deben ver dos operaciones, no Assignments. `POST` debe devolver Location del GET; `[ApiController]` valida DataAnnotations automáticamente. `GetBusById` usa la ruta `{id:int}`.

### Pruebas con Scalar (base inicialmente sin buses)

Primero POST con estos cuerpos en orden:
```json
{"vehiclePlate":"ABC-1234","fuelTankType":"A","districtId":1,"totalSeats":20}
```
```json
{"vehiclePlate":"DEF-5678","fuelTankType":"D","districtId":2,"totalSeats":40}
```
Ambos 201; registrar los IDs reales (1 y 2 si la BD es nueva). Comprobar Location y GET con cada ID: 200 con los mismos cinco campos; sin createdAt/updatedAt. Para las pruebas negativas, usar como base `{"vehiclePlate":"GHI-9012","fuelTankType":"B","districtId":3,"totalSeats":30}` y cambiar únicamente el campo indicado en cada fila; no enviar la base válida como prueba adicional.

| Prueba | Cambio | Esperado |
|---|---|---:|
| Duplicado | vehiclePlate ABC-1234 | 409 |
| Placa inválida | vehiclePlate abc-1234 | 400 |
| Placa omitida | quitar vehiclePlate | 400 |
| Tanque inválido | fuelTankType E | 400 |
| Tanque numérico | fuelTankType "0" | 400 |
| Tanque minúscula | fuelTankType a | 400 |
| Tanque omitido | quitar fuelTankType | 400 |
| Distrito inválido | districtId 4 | 400 |
| Distrito omitido | quitar districtId | 400 |
| Capacidad menor | totalSeats 19 | 400 |
| Capacidad mayor | totalSeats 41 | 400 |
| Capacidad omitida | quitar totalSeats | 400 |
| GET inexistente | /api/v1/buses/999999 | 404 |
| GET ID inválido | /api/v1/buses/0 | 400 |

Los límites 20 y 40 quedan probados con los dos POST exitosos. Conservar esos buses para el bloque 5. Si ya existen, no repetir inserciones a ciegas; usar sus IDs o placas nuevas y ajustar el conteo esperado. No agregar buses manualmente mediante SQL.

### MySQL Workbench
```sql
USE first_student;
SELECT * FROM buses ORDER BY id;
SELECT id, vehicle_plate, fuel_tank_type, district_id, total_seats,
       DATE_FORMAT(created_at, '%Y-%m-%d %H:%i:%s') AS created_at,
       DATE_FORMAT(updated_at, '%Y-%m-%d %H:%i:%s') AS updated_at
FROM buses ORDER BY id;
SELECT 'buses' AS table_name, COUNT(*) AS total FROM buses
UNION ALL SELECT 'students', COUNT(*) FROM students
UNION ALL SELECT 'assignments', COUNT(*) FROM assignments;
```
Esperado: 2 buses, 10 students, 0 assignments; auditoría no nula para ambos buses, sin auditoría en JSON. Detener la app, reiniciar, repetir GET y conteo. El seeder no debe duplicar registros. No confundir validaciones confirmadas por las pruebas con supuestos. El GET no prueba la actualización de auditoría: el examen no solicita PUT.

## 6. Errores y decisiones

- CS0246: revisar namespaces y que las clases de bloque 3 existan. `MySqlException` corresponde a MySql.Data (proveedor Oracle usado desde bloque 1).
- Unable to resolve service: registrar ambos servicios en Program.cs antes de Build.
- 404 al POST: revisar BusesController, MapControllers y puerto.
- Error de traducción de comparación del Value Object: revisar el método ExistsByVehiclePlateAsync y su HasConversion del bloque 3; no modificar hasta ver la excepción concreta.
- Error 500: revisar consola de Rider; no convertir cualquier excepción en un 400 o 409.
- Se usa la consulta de existencia y el índice único; el error 1062 durante la inserción de Bus se traduce a conflicto (su placa es la única clave única de negocio). Los demás errores de persistencia se propagan al middleware. Se conserva la validación de invariantes de Domain y se comprueba el dato en Application para devolver errores tipados. El GET reutiliza FindByIdAsync; no modifica entidad ni guarda cambios.
- No reinicializar ni borrar `first_student`. No exponer credenciales. La cadena local se configura como en bloque 1.

## 7. Qué reutilizar

Record Command/Query, contratos Handle, uso de Result, pattern matching en ActionResult Assembler, CreatedAtAction con id, [ApiController], OpenAPI y registro DI. Adaptar atributos, errores, validaciones, rutas y dependencias del enunciado. No copiar reglas de tanque, distrito y capacidad a otros negocios sin analizarlos. En bloque 5 se reutilizará IBusQueryService desde AssetsContextFacade.

## 8. GitHub — guardar bloque 4

Guardar este archivo como `bitácora bloque 4.md` en la raíz de la solución, junto a las otras bitácoras. No crear README.md de entrega hasta bloque 6. Después de confirmar todas las pruebas:

Windows:
```powershell
cd D:\apli\firstudent\eb8168u202321613.API
```
macOS:
```zsh
cd ~/apli/firstudent/eb8168u202321613.API
```
Comandos comunes:
```sh
git branch --show-current
git status
git add .
git --no-pager diff --cached --stat
git --no-pager diff --cached --check
git --no-pager diff --cached
```
Comprobar main y revisar que no haya secretos ni archivos temporales. Después:
```sh
git commit -m "feat: implement bus registration and retrieval endpoints"
git push origin main
git branch bloque-4
git push origin bloque-4
git branch -avv
git status
```
No modificar ramas bloque-1, bloque-2 o bloque-3. Si bloque-4 ya existe, revisar el commit antes de actualizarla; no forzar push. Permanecer en main para continuar. La rama es una instantánea del avance, no una rama feature para fusionar.

## 9. Estado y verificación

Código propuesto para aplicar después del bloque 3 confirmado por el usuario. Pendientes las pruebas locales de este bloque y la ejecución en macOS. El asistente no dispone del SDK .NET en este entorno y no afirma que el código haya compilado aquí. La autoría usa provisionalmente el código estudiantil como en bloques anteriores; sustituir por nombres y apellidos completos en bloque 6. Siguiente bloque: Assignments y ACL, incluyendo agrupación familiar, capacidad y concurrencia. No se generan ZIP final ni README de entrega todavía.
