# Bitácora bloque 5 — FIRSTstudent

**Assignments, ACL y reglas de negocio | NRC 8168 | u202321613 | .NET 10**

## 1. Objetivo y alcance

Completar POST `/api/v1/buses/{busId}/assignments` con `studentId` en el body, HTTP 201 y `id`, `studentId`, `busId`, `assignedAt` en el response, sin auditoría. Fuente: `apps-web-2.pdf`, páginas impresas 3–4. El examen exige unicidad de studentId, miembros del mismo parentId en el mismo bus, capacidad no excedida y fecha automática. La existencia de referencias es coherente con el modelo relacional. Se mantiene el esquema `first_student`. No se añade regla de coincidencia de distritos, entidad Parent, ni endpoints de GET Assignment/Student. Los códigos 400/404/409 y la transacción serializable son decisiones de implementación. Se mantiene .NET 10 y Scalar como adaptación de práctica al examen histórico.

## 2. Prerrequisitos y estructura

Completar las bitácoras 1–4 en orden; no se requiere UrbanFood ni archivos previos en la Mac. Se conservan NuGet, entidades, Fluent API, seeding y repositorios del bloque 3 y Buses del bloque 4. Todos los paths de código son relativos al proyecto que contiene el `.csproj`. Si el archivo ya existe, adaptar su contenido sin duplicarlo. Quitar `.gitkeep` solo de carpetas que ya tengan archivos.

Windows PowerShell:
```powershell
cd D:\apli\firstudent\eb8168u202321613.API\eb8168u202321613.API
Get-ChildItem *.csproj
dotnet --version
```
macOS Zsh (ajusta ruta si elegiste otra durante bloque 1):
```zsh
cd ~/apli/firstudent/eb8168u202321613.API/eb8168u202321613.API
ls *.csproj
dotnet --version
```
Detener la aplicación. Crear o modificar los archivos siguientes en Rider. No cambiar User Secrets, no reinstalar paquetes, no eliminar tablas.

Orden: Facade de Assets → ExternalService de Operations → Command/Errors/contrato → UnitOfWork → CommandService → Resources → Assemblers → Controller → Program.cs → pruebas.

Flujo real: Controller → Resource + busId → Command Assembler → AssignmentCommandService → transacción serializable → ACL (ExternalAssetsService → AssetsContextFacade → BusQueryService → BusRepository) → StudentRepository → AssignmentRepository (Any/Join/Count) → Domain → AddAsync → CompleteAsync → commit → Result Assembler → HTTP 201. Los resultados de negocio fallidos no escriben nada; las excepciones revierten la transacción no confirmada al liberarla. Todo usa el mismo AppDbContext scoped. SERIALIZABLE en InnoDB protege las lecturas de predicado contra inserciones concurrentes; pueden ocurrir deadlocks y timeouts, traducidos a 409 para reintentar. No se pretende garantizar una ejecución sin conflictos; se debe probar localmente. La transacción incluye las consultas, no solo SaveChanges.

## 3. Código completo (14 archivos nuevos, 3 modificaciones)
### Paso 1. `Assets/Application/Acl/IAssetsContextFacade.cs`

**Acción:** Crear. **Tipo:** Interface. Exponer la capacidad del bus sin devolver el agregado.

```csharp
namespace FirstStudent.API.Assets.Application.Acl;

/// <summary>Defines the public capabilities of Assets.</summary>
/// <remarks>Author: u202321613.</remarks>
public interface IAssetsContextFacade
{
    /// <summary>Retrieves the seating capacity of a bus.</summary>
    /// <param name="busId">The bus identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The capacity, or null if the bus does not exist.</returns>
    Task<int?> FetchBusTotalSeatsByIdAsync(
        int busId,
        CancellationToken cancellationToken = default);
}
```

### Paso 2. `Assets/Interfaces/Acl/AssetsContextFacade.cs`

**Acción:** Crear. **Tipo:** Class. Reutilizar el Query Service de Assets.

```csharp
using FirstStudent.API.Assets.Application.Acl;
using FirstStudent.API.Assets.Application.Services;
using FirstStudent.API.Assets.Domain.Model.Queries;

namespace FirstStudent.API.Assets.Interfaces.Acl;

/// <summary>Exposes bus capabilities to other contexts.</summary>
/// <param name="busQueryService">The bus query service.</param>
/// <remarks>Author: u202321613.</remarks>
public class AssetsContextFacade(IBusQueryService busQueryService)
    : IAssetsContextFacade
{
    /// <inheritdoc />
    public async Task<int?> FetchBusTotalSeatsByIdAsync(
        int busId,
        CancellationToken cancellationToken = default)
    {
        var bus = await busQueryService.Handle(
            new GetBusByIdQuery(busId), cancellationToken);

        return bus?.TotalSeats;
    }
}
```

### Paso 3. `Operations/Application/OutboundServices/IExternalAssetsService.cs`

**Acción:** Crear. **Tipo:** Interface. Definir la capacidad externa que Operations necesita.

```csharp
namespace FirstStudent.API.Operations.Application.OutboundServices;

/// <summary>Defines the Assets capabilities required by Operations.</summary>
/// <remarks>Author: u202321613.</remarks>
public interface IExternalAssetsService
{
    /// <summary>Retrieves the capacity of an external bus.</summary>
    /// <param name="busId">The bus identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The capacity, or null if not found.</returns>
    Task<int?> FetchBusCapacityAsync(
        int busId,
        CancellationToken cancellationToken = default);
}
```

### Paso 4. `Operations/Application/Internal/OutboundServices/Acl/ExternalAssetsService.cs`

**Acción:** Crear. **Tipo:** Class. Adaptar el contrato público de Assets al contrato consumidor.

```csharp
using FirstStudent.API.Assets.Application.Acl;
using FirstStudent.API.Operations.Application.OutboundServices;

namespace FirstStudent.API.Operations.Application.Internal.OutboundServices.Acl;

/// <summary>Adapts Assets capabilities for Operations.</summary>
/// <param name="assetsContextFacade">The public Assets facade.</param>
/// <remarks>Author: u202321613.</remarks>
public class ExternalAssetsService(IAssetsContextFacade assetsContextFacade)
    : IExternalAssetsService
{
    /// <inheritdoc />
    public Task<int?> FetchBusCapacityAsync(
        int busId,
        CancellationToken cancellationToken = default) =>
        assetsContextFacade.FetchBusTotalSeatsByIdAsync(
            busId, cancellationToken);
}
```

Punto de control: `dotnet build` desde la carpeta del proyecto. Corregir errores antes de seguir. Los nuevos endpoints se prueban después del registro de servicios.

### Paso 5. `Operations/Domain/Model/Commands/CreateAssignmentCommand.cs`

**Acción:** Crear. **Tipo:** Record. Combinar StudentId del body y BusId de la ruta.

```csharp
namespace FirstStudent.API.Operations.Domain.Model.Commands;

/// <summary>Represents an assignment registration command.</summary>
/// <param name="StudentId">The student identifier.</param>
/// <param name="BusId">The bus identifier.</param>
/// <remarks>Author: u202321613.</remarks>
public record CreateAssignmentCommand(int StudentId, int BusId);
```

### Paso 6. `Operations/Application/Errors/CreateAssignmentError.cs`

**Acción:** Crear. **Tipo:** Enum. Representar los errores esperados sin depender de HTTP.

```csharp
namespace FirstStudent.API.Operations.Application.Errors;

/// <summary>Defines expected assignment registration errors.</summary>
/// <remarks>Author: u202321613.</remarks>
public enum CreateAssignmentError
{
    /// <summary>An identifier is not positive.</summary>
    InvalidIdentifier,

    /// <summary>The bus does not exist.</summary>
    BusNotFound,

    /// <summary>The student does not exist.</summary>
    StudentNotFound,

    /// <summary>The student already has an assignment.</summary>
    StudentAlreadyAssigned,

    /// <summary>A family member is assigned to another bus.</summary>
    FamilyAssignedToOtherBus,

    /// <summary>The bus has no available seats.</summary>
    BusCapacityExceeded,

    /// <summary>A concurrent operation prevented registration.</summary>
    ConcurrentAssignmentConflict
}
```

### Paso 7. `Operations/Application/Services/IAssignmentCommandService.cs`

**Acción:** Crear. **Tipo:** Interface. Definir el contrato de creación de Assignment.

```csharp
using FirstStudent.API.Operations.Application.Errors;
using FirstStudent.API.Operations.Domain.Model.Aggregates;
using FirstStudent.API.Operations.Domain.Model.Commands;
using FirstStudent.API.Shared.Application.Patterns;

namespace FirstStudent.API.Operations.Application.Services;

/// <summary>Defines assignment command operations.</summary>
/// <remarks>Author: u202321613.</remarks>
public interface IAssignmentCommandService
{
    /// <summary>Handles an assignment registration command.</summary>
    /// <param name="command">The registration command.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The registered assignment or an expected error.</returns>
    Task<Result<Assignment, CreateAssignmentError>> Handle(
        CreateAssignmentCommand command,
        CancellationToken cancellationToken = default);
}
```

### Paso 8. `Shared/Domain/Repositories/IUnitOfWork.cs`

**Acción:** Modificar. **Tipo:** Interface. Conservar CompleteAsync y agregar un límite transaccional serializable.

```csharp
namespace FirstStudent.API.Shared.Domain.Repositories;

/// <summary>Defines the persistence coordination contract.</summary>
/// <remarks>Author: u202321613.</remarks>
public interface IUnitOfWork
{
    /// <summary>Saves pending changes.</summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The asynchronous save operation.</returns>
    Task CompleteAsync(
        CancellationToken cancellationToken = default);

    /// <summary>Executes an operation within a serializable transaction.</summary>
    /// <typeparam name="TResult">The operation result type.</typeparam>
    /// <param name="operation">The operation to execute.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The result after the transaction commits.</returns>
    Task<TResult> ExecuteSerializableAsync<TResult>(
        Func<CancellationToken, Task<TResult>> operation,
        CancellationToken cancellationToken = default);
}
```

### Paso 9. `Shared/Infrastructure/Persistence/EFC/Repositories/UnitOfWork.cs`

**Acción:** Modificar. **Tipo:** Class. Implementar la transacción utilizando el mismo AppDbContext scoped.

```csharp
using System.Data;
using Microsoft.EntityFrameworkCore;
using FirstStudent.API.Shared.Domain.Repositories;
using FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Configuration;

namespace FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Repositories;

/// <summary>Persists changes and coordinates transactions.</summary>
/// <param name="context">The shared database context.</param>
/// <remarks>Author: u202321613.</remarks>
public class UnitOfWork(AppDbContext context) : IUnitOfWork
{
    /// <inheritdoc />
    public async Task CompleteAsync(
        CancellationToken cancellationToken = default)
    {
        await context.SaveChangesAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<TResult> ExecuteSerializableAsync<TResult>(
        Func<CancellationToken, Task<TResult>> operation,
        CancellationToken cancellationToken = default)
    {
        await using var transaction =
            await context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable, cancellationToken);

        var result = await operation(cancellationToken);

        await transaction.CommitAsync(cancellationToken);

        return result;
    }
}
```

Punto de control: `dotnet build` desde la carpeta del proyecto. Corregir errores antes de seguir. Los nuevos endpoints se prueban después del registro de servicios.

### Paso 10. `Operations/Application/Internal/CommandServices/AssignmentCommandService.cs`

**Acción:** Crear. **Tipo:** Class. Coordinar ACL, consultas de negocio y persistencia atómica.

```csharp
using MySql.Data.MySqlClient;
using FirstStudent.API.Operations.Application.Errors;
using FirstStudent.API.Operations.Application.OutboundServices;
using FirstStudent.API.Operations.Application.Services;
using FirstStudent.API.Operations.Domain.Model.Aggregates;
using FirstStudent.API.Operations.Domain.Model.Commands;
using FirstStudent.API.Operations.Domain.Repositories;
using FirstStudent.API.Shared.Application.Patterns;
using FirstStudent.API.Shared.Domain.Repositories;

namespace FirstStudent.API.Operations.Application.Internal.CommandServices;

/// <summary>Registers assignments while enforcing family and capacity rules.</summary>
/// <param name="assignmentRepository">The assignment repository.</param>
/// <param name="studentRepository">The student repository.</param>
/// <param name="externalAssetsService">The external Assets service.</param>
/// <param name="unitOfWork">The persistence coordinator.</param>
/// <remarks>Author: u202321613.</remarks>
public class AssignmentCommandService(
    IAssignmentRepository assignmentRepository,
    IStudentRepository studentRepository,
    IExternalAssetsService externalAssetsService,
    IUnitOfWork unitOfWork) : IAssignmentCommandService
{
    /// <inheritdoc />
    public async Task<Result<Assignment, CreateAssignmentError>> Handle(
        CreateAssignmentCommand command,
        CancellationToken cancellationToken = default)
    {
        if (command.StudentId <= 0 || command.BusId <= 0)
            return Fail(CreateAssignmentError.InvalidIdentifier);

        try
        {
            return await unitOfWork.ExecuteSerializableAsync(
                ct => RegisterAsync(command, ct), cancellationToken);
        }
        catch (Exception exception) when (HasMySqlError(exception, 1062))
        {
            return Fail(CreateAssignmentError.StudentAlreadyAssigned);
        }
        catch (Exception exception) when (
            HasMySqlError(exception, 1213) || HasMySqlError(exception, 1205))
        {
            return Fail(CreateAssignmentError.ConcurrentAssignmentConflict);
        }
    }

    private async Task<Result<Assignment, CreateAssignmentError>> RegisterAsync(
        CreateAssignmentCommand command,
        CancellationToken cancellationToken)
    {
        var totalSeats = await externalAssetsService.FetchBusCapacityAsync(
            command.BusId, cancellationToken);

        if (totalSeats is null)
            return Fail(CreateAssignmentError.BusNotFound);

        var student = await studentRepository.FindByIdAsync(
            command.StudentId, cancellationToken);

        if (student is null)
            return Fail(CreateAssignmentError.StudentNotFound);

        if (await assignmentRepository.ExistsByStudentIdAsync(
                command.StudentId, cancellationToken))
            return Fail(CreateAssignmentError.StudentAlreadyAssigned);

        if (await assignmentRepository.ExistsByParentIdInOtherBusAsync(
                student.ParentId, command.BusId, cancellationToken))
            return Fail(CreateAssignmentError.FamilyAssignedToOtherBus);

        var assignedStudents = await assignmentRepository.CountByBusIdAsync(
            command.BusId, cancellationToken);

        if (assignedStudents >= totalSeats.Value)
            return Fail(CreateAssignmentError.BusCapacityExceeded);

        var assignment = new Assignment(command.StudentId, command.BusId);

        await assignmentRepository.AddAsync(assignment, cancellationToken);
        await unitOfWork.CompleteAsync(cancellationToken);

        return new Result<Assignment, CreateAssignmentError>.Success(assignment);
    }

    private static Result<Assignment, CreateAssignmentError> Fail(
        CreateAssignmentError error) =>
        new Result<Assignment, CreateAssignmentError>.Failure(error);

    private static bool HasMySqlError(Exception exception, int number)
    {
        for (Exception? current = exception;
             current is not null;
             current = current.InnerException)
        {
            if (current is MySqlException mysql && mysql.Number == number)
                return true;
        }

        return false;
    }
}
```

Punto de control: `dotnet build` desde la carpeta del proyecto. Corregir errores antes de seguir. Los nuevos endpoints se prueban después del registro de servicios.

### Paso 11. `Operations/Interfaces/REST/Resources/CreateAssignmentResource.cs`

**Acción:** Crear. **Tipo:** Record. Representar únicamente StudentId del cuerpo del POST.

```csharp
using System.ComponentModel.DataAnnotations;

namespace FirstStudent.API.Operations.Interfaces.REST.Resources;

/// <summary>Represents assignment registration data.</summary>
/// <remarks>Author: u202321613.</remarks>
public record CreateAssignmentResource
{
    /// <summary>Gets the student identifier.</summary>
    [Range(1, int.MaxValue)]
    public int StudentId { get; init; }
}
```

### Paso 12. `Operations/Interfaces/REST/Resources/AssignmentResource.cs`

**Acción:** Crear. **Tipo:** Record. Representar la salida REST sin auditoría.

```csharp
namespace FirstStudent.API.Operations.Interfaces.REST.Resources;

/// <summary>Represents public assignment information.</summary>
/// <param name="Id">The assignment identifier.</param>
/// <param name="StudentId">The student identifier.</param>
/// <param name="BusId">The bus identifier.</param>
/// <param name="AssignedAt">The assignment timestamp in UTC.</param>
/// <remarks>Author: u202321613.</remarks>
public record AssignmentResource(
    int Id,
    int StudentId,
    int BusId,
    DateTime AssignedAt);
```

### Paso 13. `Operations/Interfaces/REST/Transform/CreateAssignmentCommandFromResourceAssembler.cs`

**Acción:** Crear. **Tipo:** Static Class. Transformar el body y la ruta en un Command.

```csharp
using FirstStudent.API.Operations.Domain.Model.Commands;
using FirstStudent.API.Operations.Interfaces.REST.Resources;

namespace FirstStudent.API.Operations.Interfaces.REST.Transform;

/// <summary>Assembles assignment registration commands.</summary>
/// <remarks>Author: u202321613.</remarks>
public static class CreateAssignmentCommandFromResourceAssembler
{
    /// <summary>Transforms a resource and route identifier into a command.</summary>
    /// <param name="resource">The registration resource.</param>
    /// <param name="busId">The bus identifier from the route.</param>
    /// <returns>The registration command.</returns>
    public static CreateAssignmentCommand ToCommandFromResource(
        CreateAssignmentResource resource, int busId) =>
        new(resource.StudentId, busId);
}
```

### Paso 14. `Operations/Interfaces/REST/Transform/AssignmentResourceFromEntityAssembler.cs`

**Acción:** Crear. **Tipo:** Static Class. Transformar el agregado en el Resource público.

```csharp
using FirstStudent.API.Operations.Domain.Model.Aggregates;
using FirstStudent.API.Operations.Interfaces.REST.Resources;

namespace FirstStudent.API.Operations.Interfaces.REST.Transform;

/// <summary>Assembles assignment response resources.</summary>
/// <remarks>Author: u202321613.</remarks>
public static class AssignmentResourceFromEntityAssembler
{
    /// <summary>Transforms an assignment into a response resource.</summary>
    /// <param name="entity">The assignment aggregate.</param>
    /// <returns>The corresponding resource.</returns>
    public static AssignmentResource ToResourceFromEntity(Assignment entity) =>
        new(entity.Id, entity.StudentId, entity.BusId, entity.AssignedAt);
}
```

### Paso 15. `Operations/Interfaces/REST/Transform/ActionResultFromCreateAssignmentResultAssembler.cs`

**Acción:** Crear. **Tipo:** Static Class. Convertir Result en HTTP 201, 400, 404, 409 o 500.

```csharp
using Microsoft.AspNetCore.Mvc;
using FirstStudent.API.Operations.Application.Errors;
using FirstStudent.API.Operations.Domain.Model.Aggregates;
using FirstStudent.API.Shared.Application.Patterns;

namespace FirstStudent.API.Operations.Interfaces.REST.Transform;

/// <summary>Assembles HTTP responses from assignment registration outcomes.</summary>
/// <remarks>Author: u202321613.</remarks>
public static class ActionResultFromCreateAssignmentResultAssembler
{
    /// <summary>Converts a registration outcome into an HTTP response.</summary>
    /// <param name="result">The application result.</param>
    /// <param name="controller">The REST controller.</param>
    /// <returns>The corresponding HTTP action result.</returns>
    public static ActionResult ToActionResultFromCreateAssignmentResult(
        Result<Assignment, CreateAssignmentError> result,
        ControllerBase controller) => result switch
    {
        Result<Assignment, CreateAssignmentError>.Success success =>
            controller.StatusCode(
                StatusCodes.Status201Created,
                AssignmentResourceFromEntityAssembler.ToResourceFromEntity(success.Value)),

        Result<Assignment, CreateAssignmentError>.Failure failure =>
            failure.Error switch
            {
                CreateAssignmentError.InvalidIdentifier => controller.Problem(
                    statusCode: 400, detail: "Student and bus identifiers must be positive."),
                CreateAssignmentError.BusNotFound => controller.Problem(
                    statusCode: 404, detail: "The requested bus was not found."),
                CreateAssignmentError.StudentNotFound => controller.Problem(
                    statusCode: 404, detail: "The requested student was not found."),
                CreateAssignmentError.StudentAlreadyAssigned => controller.Problem(
                    statusCode: 409, detail: "The student already has an assignment."),
                CreateAssignmentError.FamilyAssignedToOtherBus => controller.Problem(
                    statusCode: 409, detail: "A family member is assigned to another bus."),
                CreateAssignmentError.BusCapacityExceeded => controller.Problem(
                    statusCode: 409, detail: "The bus has no available seats."),
                CreateAssignmentError.ConcurrentAssignmentConflict => controller.Problem(
                    statusCode: 409, detail: "A concurrent assignment prevented registration. Retry the request."),
                _ => controller.Problem(
                    statusCode: 500, detail: "An unexpected error occurred.")
            },

        _ => controller.Problem(
            statusCode: 500, detail: "An unexpected error occurred.")
    };
}
```

### Paso 16. `Operations/Interfaces/REST/BusAssignmentsController.cs`

**Acción:** Crear. **Tipo:** REST Controller. Exponer el POST anidado sin crear operaciones adicionales.

```csharp
using Microsoft.AspNetCore.Mvc;
using FirstStudent.API.Operations.Application.Services;
using FirstStudent.API.Operations.Interfaces.REST.Resources;
using FirstStudent.API.Operations.Interfaces.REST.Transform;

namespace FirstStudent.API.Operations.Interfaces.REST;

/// <summary>Exposes student assignment registration.</summary>
/// <param name="assignmentCommandService">The assignment command service.</param>
/// <remarks>Author: u202321613.</remarks>
[ApiController]
[Route("api/v1/buses/{busId:int}/assignments")]
public class BusAssignmentsController(
    IAssignmentCommandService assignmentCommandService) : ControllerBase
{
    /// <summary>Registers a student assignment to a bus.</summary>
    /// <param name="busId">The bus identifier from the route.</param>
    /// <param name="resource">The registration data.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The registered assignment or an HTTP error.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(AssignmentResource), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateAssignment(
        [FromRoute] int busId,
        [FromBody] CreateAssignmentResource resource,
        CancellationToken cancellationToken)
    {
        var command = CreateAssignmentCommandFromResourceAssembler
            .ToCommandFromResource(resource, busId);

        var result = await assignmentCommandService.Handle(command, cancellationToken);

        return ActionResultFromCreateAssignmentResultAssembler
            .ToActionResultFromCreateAssignmentResult(result, this);
    }
}
```

Punto de control: `dotnet build` desde la carpeta del proyecto. Corregir errores antes de seguir. Los nuevos endpoints se prueban después del registro de servicios.

### Paso 17. `Program.cs`

**Acción:** Modificar. **Tipo:** Entry Point. Registrar los servicios de ACL y Assignment, conservando la configuración anterior.

```csharp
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
```

## 4. Cambios de Program.cs respecto al bloque 4

Imports nuevos:
```diff
+ using FirstStudent.API.Assets.Application.Acl;
+ using FirstStudent.API.Assets.Interfaces.Acl;
+ using FirstStudent.API.Operations.Application.Internal.CommandServices;
+ using FirstStudent.API.Operations.Application.Internal.OutboundServices.Acl;
+ using FirstStudent.API.Operations.Application.OutboundServices;
+ using FirstStudent.API.Operations.Application.Services;
```
Dentro de Assets:
```csharp
builder.Services.AddScoped<IAssetsContextFacade, AssetsContextFacade>();
```
Dentro de Operations:
```csharp
builder.Services.AddScoped<IExternalAssetsService, ExternalAssetsService>();
builder.Services.AddScoped<IAssignmentCommandService, AssignmentCommandService>();
```
No se elimina ninguna configuración; se conservan MySQL, Seeder, UnitOfWork, repositorios, Buses, Scalar y OpenAPI. No se registra otra instancia de DbContext. No se cambia el modelo de la base de datos.

## 5. Pruebas funcionales

Windows y macOS, desde el proyecto:
```sh
dotnet restore
dotnet build
dotnet run --launch-profile http
```
Abrir `/scalar/v1` y `/openapi/v1.json` en el puerto de consola. Deben aparecer POST /api/v1/buses, GET /api/v1/buses/{id} y POST /api/v1/buses/{busId}/assignments. Usar IDs reales: se presupone Bus 1 (ABC-1234, 20 asientos) y Bus 2 (DEF-5678, 40 asientos), 10 estudiantes y 0 assignments al comenzar.

Ejecutar estas pruebas en orden en Scalar, usando POST al path `/api/v1/buses/{busId}/assignments`. Los cuerpos se copian directamente:

| Prueba | busId | JSON | HTTP esperado |
|---|---:|---|---:|
| Bus inexistente | 999999 | `{"studentId":1}` | 404 |
| Student inexistente | 1 | `{"studentId":999999}` | 404 |
| Student omitido | 1 | `{}` | 400 |
| Student cero | 1 | `{"studentId":0}` | 400 |
| Bus cero | 0 | `{"studentId":1}` | 400 |
| Emma al bus 1 | 1 | `{"studentId":1}` | 201 |
| Emma duplicada | 2 | `{"studentId":1}` | 409 |
| Liam en bus distinto | 2 | `{"studentId":2}` | 409 |
| Liam junto a Emma | 1 | `{"studentId":2}` | 201 |
| Olivia de otra familia | 2 | `{"studentId":3}` | 201 |
| Noah en bus distinto de Olivia | 1 | `{"studentId":4}` | 409 |
| Noah junto a Olivia | 2 | `{"studentId":4}` | 201 |

El último resultado esperado es cuatro assignments, no más. Cada éxito 201 contiene assignedAt autogenerado y no contiene createdAt/updatedAt. Un GET Bus 1 y Bus 2 después de reiniciar debe seguir retornando 200. No repetir éxitos sobre datos ya registrados sin esperar 409.

```sql
USE first_student;
SELECT a.id, a.student_id, s.first_name, s.last_name, s.parent_id,
       a.bus_id, b.vehicle_plate, b.total_seats,
       DATE_FORMAT(a.assigned_at, '%Y-%m-%d %H:%i:%s') AS assigned_at,
       DATE_FORMAT(a.created_at, '%Y-%m-%d %H:%i:%s') AS created_at,
       DATE_FORMAT(a.updated_at, '%Y-%m-%d %H:%i:%s') AS updated_at
FROM assignments a
JOIN students s ON s.id = a.student_id
JOIN buses b ON b.id = a.bus_id
ORDER BY a.id;

SELECT s.parent_id, COUNT(DISTINCT a.bus_id) AS bus_count
FROM assignments a JOIN students s ON s.id = a.student_id
GROUP BY s.parent_id
HAVING COUNT(DISTINCT a.bus_id) > 1;

SELECT b.id, b.total_seats, COUNT(a.id) AS assigned_students
FROM buses b LEFT JOIN assignments a ON a.bus_id = b.id
GROUP BY b.id, b.total_seats;

SELECT 'buses' AS table_name, COUNT(*) AS total FROM buses
UNION ALL SELECT 'students', COUNT(*) FROM students
UNION ALL SELECT 'assignments', COUNT(*) FROM assignments;
```
Esperado: Emma/Liam bus 1, Olivia/Noah bus 2, fechas no nulas; consulta de familias conflictivas sin filas, 2 asignaciones por bus. Conteos 2/10/4; repetir después de reiniciar. El JOIN prueba relaciones, no el recorrido ACL por sí mismo.

## 6. Prueba de capacidad en esquema aislado (importante)

Con solo 10 estudiantes y capacidad mínima 20, no se puede demostrar saturación con el Seeder original. No modificar el Seeder ni la BD principal. Crear un esquema de prueba mediante un override temporal de configuración en la terminal, detener previamente FIRSTstudent. El valor temporal tiene prioridad sobre User Secrets. Sustituir TU_PASSWORD localmente (no guardar ni publicar). Si el esquema de prueba ya existe, usar otro nombre nuevo y adaptar el SQL.

Windows PowerShell:
```powershell
$env:ConnectionStrings__DefaultConnection = 'Server=127.0.0.1;Port=3306;Database=first_student_capacity_test;User=root;Password=TU_PASSWORD'
dotnet run --launch-profile http
```
Al terminar: Ctrl+C y `Remove-Item Env:ConnectionStrings__DefaultConnection`. macOS Zsh:
```zsh
export ConnectionStrings__DefaultConnection='Server=127.0.0.1;Port=3306;Database=first_student_capacity_test;User=root;Password=TU_PASSWORD'
dotnet run --launch-profile http
```
Al terminar: Ctrl+C y `unset ConnectionStrings__DefaultConnection`. No ejecutar con otro perfil desde Rider mientras se prueba la BD aislada. Confirmar esquema antes de insertar. La contraseña es local; no copiar comandos con credenciales al repositorio ni al chat.

Registrar en Scalar un Bus de 20 asientos:
```json
{"vehiclePlate":"TST-0001","fuelTankType":"A","districtId":1,"totalSeats":20}
```
Anotar ID real (se espera 1 en un esquema nuevo). Insertar exclusivamente en el esquema de prueba once estudiantes adicionales con parentId distintos:
```sql
USE first_student_capacity_test;
INSERT INTO students (id, first_name, last_name, district_id, parent_id) VALUES
(11,'Test11','Capacity',1,201),
(12,'Test12','Capacity',1,202),
(13,'Test13','Capacity',1,203),
(14,'Test14','Capacity',1,204),
(15,'Test15','Capacity',1,205),
(16,'Test16','Capacity',1,206),
(17,'Test17','Capacity',1,207),
(18,'Test18','Capacity',1,208),
(19,'Test19','Capacity',1,209),
(20,'Test20','Capacity',1,210),
(21,'Test21','Capacity',1,211);
```
Asignar StudentId 1–20 al mismo bus, todos deben retornar 201. Ajustar puerto y busId a valores reales. Desde otra terminal PowerShell:
```powershell
$base = 'http://localhost:5047'
$busId = 1
1..20 | ForEach-Object {
    $body = @{ studentId = $_ } | ConvertTo-Json -Compress
    $response = Invoke-WebRequest -UseBasicParsing -Method Post -Uri "$base/api/v1/buses/$busId/assignments" -ContentType 'application/json' -Body $body -ErrorAction Stop
    "Student $_ : $($response.StatusCode)"
}
```
macOS Zsh:
```zsh
base='http://localhost:5047'
busId=1
for i in {1..20}; do
  status=$(curl -sS -o /tmp/firststudent-capacity-response.json -w '%{http_code}' -X POST "$base/api/v1/buses/$busId/assignments" -H 'Content-Type: application/json' -d "{\"studentId\":$i}")
  echo "Student $i: $status"
  if [[ "$status" != 201 ]]; then
    cat /tmp/firststudent-capacity-response.json
    break
  fi
done
```
Si falla una solicitud, detenerse y revisar el resultado; no seguir insertando indiscriminadamente. En Scalar intentar asignar `{"studentId":21}` al mismo bus. Esperado HTTP 409 con `The bus has no available seats.`. MySQL:
```sql
USE first_student_capacity_test;
SELECT b.id, b.total_seats, COUNT(a.id) AS assigned_students
FROM buses b LEFT JOIN assignments a ON a.bus_id = b.id
GROUP BY b.id, b.total_seats;
```
Esperado 20/20. Detener la ejecución de prueba, eliminar el override de la terminal y ejecutar normalmente con el User Secret original. Verificar `first_student` mantiene 2 buses, 10 estudiantes y 4 asignaciones. El esquema de prueba se deja separado; no es necesario borrarlo. Prueba adicional opcional de concurrencia: en un esquema de prueba nuevo con dos buses, enviar simultáneamente solicitudes para estudiantes 1 y 2 de la misma familia hacia buses distintos; como máximo una puede persistir, la otra debe rechazarse (conflicto familiar o transaccional). Para capacidad concurrente, preparar 19 asignaciones y enviar simultáneamente estudiantes 20 y 21; el total nunca debe superar 20. No se considera verificado hasta ejecutar las pruebas. Una respuesta 409 por concurrencia permite reintentar y reevaluar la regla.

## 7. Errores y decisiones

| Síntoma | Revisión |
|---|---|
| CS0246 | Rutas, namespaces, imports. |
| CS0535 | Reemplazar interfaz e implementación de UnitOfWork conjuntamente. |
| Unable to resolve service | Tres nuevos registros DI. |
| 500 en POST | Leer excepción de Rider; revisar JOIN, provider y transacción. |
| 409 por deadlock/timeout | Reintentar, no eliminar datos; si persiste, investigar bloqueo. |
| 409 por familia | Probar con hermano en el mismo bus. |
| 409 por capacidad | Revisar COUNT y TotalSeats. |
| Fecha de auditoría nula | Interceptor y mapeo del bloque 3. |

Se conserva la estructura de tablas. `EnsureCreatedAsync` no actualiza esquemas existentes. El manejo del 1062 supone que la inserción de Assignment solo puede colisionar por StudentId (ID autogenerado); los demás errores inesperados no se ocultan. La serialización supone MySQL InnoDB y todas las operaciones de este flujo en el mismo DbContext scoped. No se agregan reglas de distritos, no se cambia la capacidad ni se reserva asiento para hermanos aún no asignados. Se utiliza UTC, como en el bloque 3. No se ha compilado ni ejecutado este bloque en este entorno; los bloques anteriores fueron confirmados por el usuario, estos resultados son esperados.

## 8. Reutilización

- ACL: proveedor publica solo lo necesario, consumidor define y adapta su propio contrato. Cambiar el tipo de dato según el caso.
- Nested POST: id del padre en la ruta, id del objeto relacionado en body, assembler combina ambos.
- Result, errors, resource y action result assembler: reutilizar estructura, cambiar reglas y datos.
- JOIN + AnyAsync: detectar incompatibilidad entre registros del mismo contexto.
- CountAsync: comprobar límites de capacidad.
- UnitOfWork serializable: reutilizar cuando haya invariantes entre varias filas concurrentes, no imponer en todo endpoint; adaptar manejo de errores al proveedor.

## 9. GitHub y cierre

Guardar esta bitácora en la raíz de la solución, junto a bitácoras 1–4. No crear README.md de entrega hasta bloque 6. Después de las pruebas, desde raíz de solución:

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
Comprobar `main`, revisar credenciales y cambios antes de confirmar:
```sh
git commit -m "feat: implement student assignments and assets ACL"
git push origin main
git branch bloque-5
git push origin bloque-5
git branch -avv
git status
```
No actualizar bloque-1 a bloque-4; son fotografías del avance. Si bloque-5 ya existe, inspeccionar antes de modificar, no forzar push. Mantener main para el bloque 6.

Checklist: ACL; Command/Errors/Service; transacción; Resources/Assemblers/Controller; DI; build; tres operaciones Scalar; 12 pruebas de la tabla; auditoría y persistencia; capacidad aislada (registrar si queda pendiente); regresión; bitácora y ramas. Confirmar resultados reales y errores antes de avanzar. Entregables definitivos y README solo al terminar la auditoría del bloque 6.
