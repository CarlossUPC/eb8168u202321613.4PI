# Bitácora bloque 3 — FIRSTstudent

## Objetivo, alcance y prerrequisitos

Construir el dominio, persistencia y Database Seeding de FIRSTstudent sobre los bloques 1 y 2. Proyecto `eb8168u202321613.API`, namespace `FirstStudent.API`, .NET 10, MySQL `first_student`, Rider y Scalar. Fuente del negocio: `apps-web-2.pdf`, enunciado FIRSTstudent 2025-10 (NRC original 4395); adaptación de práctica NRC 8168 y .NET 10. Los diez estudiantes se reproducen exactamente. Esta bitácora no requiere UrbanFood: basta reconstruir previamente los bloques 1 y 2 con sus bitácoras. No es el README de entrega. Tiempo objetivo: 35 min.

### Reglas y decisiones

| Regla | Implementación |
|---|---|
| Placa de tres letras mayúsculas, guion y cuatro dígitos | VehiclePlate |
| Placa única | IBusRepository + índice único; servicio en bloque 4 |
| FuelTankType A/B/C/D | Enum convertido a string |
| DistrictId 1, 2 o 3 | Bus y Student |
| TotalSeats 20–40 inclusive | Bus |
| StudentId único por Assignment | Consulta + índice único; servicio en bloque 5 |
| Familia del mismo ParentId en un solo bus | JOIN Assignment–Student; servicio en bloque 5 |
| Capacidad máxima | CountByBusIdAsync; ACL de Assets y servicio en bloque 5 |
| AssignedAt automático | Constructor de Assignment, UTC |
| Auditoría Bus/Assignment | Shared y EntityFrameworkCore.CreatedUpdatedDate |
| Datos iniciales | StudentSeeder con UseSeeding y UseAsyncSeeding |

No exigir coincidencia de distritos ni crear Parent ni endpoints adicionales. IDs de referencias positivos como decisión técnica; ParentId es un int obligatorio, no se añade un rango de negocio. Student no hereda AggregateRoot. El enum se guarda como texto; AssignedAt y auditoría se guardan en UTC. Los comentarios de autoría conservan el código provisional del bloque anterior; completar nombres y apellidos en bloque 6. La regla de capacidad y agrupación familiar todavía no está ejecutada por un Command Service; su garantía frente a concurrencia requiere tratamiento adicional en el bloque 5.

## Ubicación y preparación

Windows PowerShell (desde Rider):

```powershell
cd D:\apli\firstudent\eb8168u202321613.API\eb8168u202321613.API
Get-ChildItem *.csproj
dotnet --version
```

macOS Zsh (ejemplo si creaste la solución bajo ~/Documents/apli siguiendo las bitácoras 1 y 2):

```zsh
cd "$HOME/Documents/apli/firstudent/eb8168u202321613.API/eb8168u202321613.API"
ls *.csproj
dotnet --version
```

En ambos sistemas: detener la API; comprobar que el proyecto se llama FirstStudent.API a nivel de namespace y que MySQL está iniciado. Si en la Mac elegiste otra ruta, ajustar el `cd`. No copiar secretos de Windows. En el directorio del .csproj, si falta UserSecretsId, ejecutar `dotnet user-secrets init`; configurar la conexión local con `dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=127.0.0.1;Port=3306;Database=first_student;User=root;Password=TU_PASSWORD"` (sustituir por la contraseña local, no subirla al repo). No cambiar el UserSecretsId existente ni copiar el de UrbanFood. Si la contraseña contiene caracteres especiales de shell o de una cadena MySQL, usar el editor de User Secrets y escapar los valores correctamente. Ejecutar con perfil Development.

## Archivos y camino de implementación

Crear los 14 archivos de Assets y Operations indicados abajo en las carpetas preparadas por el bloque 2; reemplazar únicamente AppDbContext.cs y Program.cs de Shared/raíz. Mantener todos los otros archivos del bloque 2. Si una carpeta no existe, usar New > Directory de Rider. En macOS también se puede usar mkdir -p; en PowerShell New-Item -ItemType Directory -Force. No son necesarios archivos C# vacíos en las carpetas futuras.

Orden: Value Objects/Enum → Domain → Repository contracts → Implementaciones → Fluent API → StudentSeeder → AppDbContext → Program.cs → ejecución. El flujo real al arrancar es Program.cs → DI/AppDbContext → modelo relacional → EnsureCreatedAsync → UseAsyncSeeding → API. Las consultas particulares se ejecutarán desde Application en los bloques 4 y 5.

## Paso 1. `EFuelTankType.cs`

- Ruta: `Assets/Domain/Model/ValueObjects/EFuelTankType.cs`
- Tipo: Enum
- Acción: Crear
- Responsabilidad: Define los cuatro tipos de tanque permitidos.

```csharp
namespace FirstStudent.API.Assets.Domain.Model.ValueObjects;

/// <summary>Defines supported fuel tank types.</summary>
/// <remarks>Author: u202321613.</remarks>
public enum EFuelTankType
{
    /// <summary>Fuel tank type A.</summary>
    A,
    /// <summary>Fuel tank type B.</summary>
    B,
    /// <summary>Fuel tank type C.</summary>
    C,
    /// <summary>Fuel tank type D.</summary>
    D
}
```

## Paso 2. `VehiclePlate.cs`

- Ruta: `Assets/Domain/Model/ValueObjects/VehiclePlate.cs`
- Tipo: Sealed record
- Acción: Crear
- Responsabilidad: Valida el formato de placa. Reutiliza la lógica de UrbanFood.

```csharp
using System.Text.RegularExpressions;

namespace FirstStudent.API.Assets.Domain.Model.ValueObjects;

/// <summary>Represents a validated vehicle plate.</summary>
/// <remarks>Author: u202321613.</remarks>
public sealed record VehiclePlate
{
    /// <summary>Gets the vehicle plate value.</summary>
    public string Value { get; }

    /// <summary>Creates a plate with a valid format.</summary>
    /// <param name="value">The vehicle plate.</param>
    /// <exception cref="ArgumentException">The plate is invalid.</exception>
    public VehiclePlate(string value)
    {
        if (string.IsNullOrWhiteSpace(value) ||
            !Regex.IsMatch(value, @"\A[A-Z]{3}-[0-9]{4}\z"))
        {
            throw new ArgumentException(
                "Vehicle plate must match the format ABC-1234.", nameof(value));
        }

        Value = value;
    }
}
```

## Paso 3. `Bus.cs`

- Ruta: `Assets/Domain/Model/Aggregates/Bus.cs`
- Tipo: Class — Aggregate Root
- Acción: Crear
- Responsabilidad: Protege las invariantes de Bus.

```csharp
using FirstStudent.API.Assets.Domain.Model.ValueObjects;
using FirstStudent.API.Shared.Domain.Model.Aggregates.Internal;

namespace FirstStudent.API.Assets.Domain.Model.Aggregates;

/// <summary>Represents a bus in the Assets bounded context.</summary>
/// <remarks>Author: u202321613.</remarks>
public class Bus : AggregateRoot
{
    /// <summary>Gets the vehicle plate.</summary>
    public VehiclePlate VehiclePlate { get; private set; }

    /// <summary>Gets the fuel tank type.</summary>
    public EFuelTankType FuelTankType { get; private set; }

    /// <summary>Gets the district identifier.</summary>
    public int DistrictId { get; private set; }

    /// <summary>Gets the total number of seats.</summary>
    public int TotalSeats { get; private set; }

    private Bus()
    {
        VehiclePlate = null!;
    }

    /// <summary>Creates a bus with valid registration data.</summary>
    /// <param name="vehiclePlate">The vehicle plate.</param>
    /// <param name="fuelTankType">The fuel tank type.</param>
    /// <param name="districtId">The district identifier.</param>
    /// <param name="totalSeats">The seating capacity.</param>
    public Bus(VehiclePlate vehiclePlate, EFuelTankType fuelTankType,
        int districtId, int totalSeats)
    {
        ArgumentNullException.ThrowIfNull(vehiclePlate);

        if (!Enum.IsDefined(fuelTankType))
            throw new ArgumentException("Invalid fuel tank type.", nameof(fuelTankType));

        if (districtId is < 1 or > 3)
            throw new ArgumentOutOfRangeException(nameof(districtId),
                "District identifier must be 1, 2 or 3.");

        if (totalSeats is < 20 or > 40)
            throw new ArgumentOutOfRangeException(nameof(totalSeats),
                "Total seats must be between 20 and 40.");

        VehiclePlate = vehiclePlate;
        FuelTankType = fuelTankType;
        DistrictId = districtId;
        TotalSeats = totalSeats;
    }
}
```

## Paso 4. `Student.cs`

- Ruta: `Operations/Domain/Model/Entities/Student.cs`
- Tipo: Class — Entity
- Acción: Crear
- Responsabilidad: Representa al estudiante y permite el seeding con ID definido.

```csharp
namespace FirstStudent.API.Operations.Domain.Model.Entities;

/// <summary>Represents a student in the Operations bounded context.</summary>
/// <remarks>Author: u202321613.</remarks>
public class Student
{
    /// <summary>Gets the student identifier.</summary>
    public int Id { get; private set; }

    /// <summary>Gets the first name.</summary>
    public string FirstName { get; private set; }

    /// <summary>Gets the last name.</summary>
    public string LastName { get; private set; }

    /// <summary>Gets the district identifier.</summary>
    public int DistrictId { get; private set; }

    /// <summary>Gets the parent identifier.</summary>
    public int ParentId { get; private set; }

    private Student()
    {
        FirstName = null!;
        LastName = null!;
    }

    /// <summary>Creates a student with valid data.</summary>
    /// <param name="firstName">The first name.</param>
    /// <param name="lastName">The last name.</param>
    /// <param name="districtId">The district identifier.</param>
    /// <param name="parentId">The parent identifier.</param>
    public Student(string firstName, string lastName, int districtId, int parentId)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(firstName);
        ArgumentException.ThrowIfNullOrWhiteSpace(lastName);

        if (districtId is < 1 or > 3)
            throw new ArgumentOutOfRangeException(nameof(districtId),
                "District identifier must be 1, 2 or 3.");

        FirstName = firstName;
        LastName = lastName;
        DistrictId = districtId;
        ParentId = parentId;
    }

    /// <summary>Creates a student with a predefined seed identifier.</summary>
    /// <param name="id">The seed identifier.</param>
    /// <param name="firstName">The first name.</param>
    /// <param name="lastName">The last name.</param>
    /// <param name="districtId">The district identifier.</param>
    /// <param name="parentId">The parent identifier.</param>
    /// <returns>The student to seed.</returns>
    public static Student CreateSeed(int id, string firstName, string lastName,
        int districtId, int parentId)
    {
        if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id));

        return new Student(firstName, lastName, districtId, parentId) { Id = id };
    }
}
```

## Paso 5. `Assignment.cs`

- Ruta: `Operations/Domain/Model/Aggregates/Assignment.cs`
- Tipo: Class — Aggregate Root
- Acción: Crear
- Responsabilidad: Representa la asignación y genera AssignedAt en UTC.

```csharp
using FirstStudent.API.Shared.Domain.Model.Aggregates.Internal;

namespace FirstStudent.API.Operations.Domain.Model.Aggregates;

/// <summary>Represents a student assignment to a bus.</summary>
/// <remarks>Author: u202321613.</remarks>
public class Assignment : AggregateRoot
{
    /// <summary>Gets the student identifier.</summary>
    public int StudentId { get; private set; }

    /// <summary>Gets the bus identifier.</summary>
    public int BusId { get; private set; }

    /// <summary>Gets the assignment timestamp in UTC.</summary>
    public DateTime AssignedAt { get; private set; }

    private Assignment() { }

    /// <summary>Creates an assignment with the current timestamp.</summary>
    /// <param name="studentId">The student identifier.</param>
    /// <param name="busId">The bus identifier.</param>
    public Assignment(int studentId, int busId)
    {
        if (studentId <= 0) throw new ArgumentOutOfRangeException(nameof(studentId));
        if (busId <= 0) throw new ArgumentOutOfRangeException(nameof(busId));

        StudentId = studentId;
        BusId = busId;
        AssignedAt = DateTime.UtcNow;
    }
}
```

Punto de control intermedio (PowerShell o Zsh, dentro de la carpeta del proyecto):

```sh
dotnet build
```

Si hay errores, corregir antes de continuar.

## Paso 6. `IBusRepository.cs`

- Ruta: `Assets/Domain/Repositories/IBusRepository.cs`
- Tipo: Interface
- Acción: Crear
- Responsabilidad: Contrato de persistencia y unicidad de placa.

```csharp
using FirstStudent.API.Assets.Domain.Model.Aggregates;
using FirstStudent.API.Assets.Domain.Model.ValueObjects;
using FirstStudent.API.Shared.Domain.Repositories;

namespace FirstStudent.API.Assets.Domain.Repositories;

/// <summary>Defines bus persistence operations.</summary>
/// <remarks>Author: u202321613.</remarks>
public interface IBusRepository : IBaseRepository<Bus>
{
    /// <summary>Checks whether a vehicle plate is registered.</summary>
    /// <param name="vehiclePlate">The vehicle plate.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if the plate exists.</returns>
    Task<bool> ExistsByVehiclePlateAsync(VehiclePlate vehiclePlate,
        CancellationToken cancellationToken = default);
}
```

## Paso 7. `IStudentRepository.cs`

- Ruta: `Operations/Domain/Repositories/IStudentRepository.cs`
- Tipo: Interface
- Acción: Crear
- Responsabilidad: Reutiliza FindByIdAsync para consultar estudiantes.

```csharp
using FirstStudent.API.Operations.Domain.Model.Entities;
using FirstStudent.API.Shared.Domain.Repositories;

namespace FirstStudent.API.Operations.Domain.Repositories;

/// <summary>Defines student persistence operations.</summary>
/// <remarks>Author: u202321613.</remarks>
public interface IStudentRepository : IBaseRepository<Student>
{
}
```

## Paso 8. `IAssignmentRepository.cs`

- Ruta: `Operations/Domain/Repositories/IAssignmentRepository.cs`
- Tipo: Interface
- Acción: Crear
- Responsabilidad: Define las consultas necesarias para unicidad, agrupación familiar y capacidad.

```csharp
using FirstStudent.API.Operations.Domain.Model.Aggregates;
using FirstStudent.API.Shared.Domain.Repositories;

namespace FirstStudent.API.Operations.Domain.Repositories;

/// <summary>Defines assignment persistence operations.</summary>
/// <remarks>Author: u202321613.</remarks>
public interface IAssignmentRepository : IBaseRepository<Assignment>
{
    /// <summary>Checks whether a student already has an assignment.</summary>
    /// <param name="studentId">The student identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if an assignment exists.</returns>
    Task<bool> ExistsByStudentIdAsync(int studentId,
        CancellationToken cancellationToken = default);

    /// <summary>Checks whether a family member is assigned to another bus.</summary>
    /// <param name="parentId">The parent identifier.</param>
    /// <param name="busId">The requested bus identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>True if a conflicting family assignment exists.</returns>
    Task<bool> ExistsByParentIdInOtherBusAsync(int parentId, int busId,
        CancellationToken cancellationToken = default);

    /// <summary>Counts assignments for a bus.</summary>
    /// <param name="busId">The bus identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The number of assigned students.</returns>
    Task<int> CountByBusIdAsync(int busId,
        CancellationToken cancellationToken = default);
}
```

## Paso 9. `BusRepository.cs`

- Ruta: `Assets/Infrastructure/Persistence/EFC/Repositories/BusRepository.cs`
- Tipo: Class
- Acción: Crear
- Responsabilidad: Implementa la consulta de existencia de placa.

```csharp
using Microsoft.EntityFrameworkCore;
using FirstStudent.API.Assets.Domain.Model.Aggregates;
using FirstStudent.API.Assets.Domain.Model.ValueObjects;
using FirstStudent.API.Assets.Domain.Repositories;
using FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace FirstStudent.API.Assets.Infrastructure.Persistence.EFC.Repositories;

/// <summary>Implements bus persistence operations.</summary>
/// <param name="context">The database context.</param>
/// <remarks>Author: u202321613.</remarks>
public class BusRepository(AppDbContext context)
    : BaseRepository<Bus>(context), IBusRepository
{
    /// <inheritdoc />
    public Task<bool> ExistsByVehiclePlateAsync(VehiclePlate vehiclePlate,
        CancellationToken cancellationToken = default) =>
        Context.Set<Bus>().AnyAsync(bus => bus.VehiclePlate == vehiclePlate,
            cancellationToken);
}
```

## Paso 10. `StudentRepository.cs`

- Ruta: `Operations/Infrastructure/Persistence/EFC/Repositories/StudentRepository.cs`
- Tipo: Class
- Acción: Crear
- Responsabilidad: Implementa persistencia genérica de Student.

```csharp
using FirstStudent.API.Operations.Domain.Model.Entities;
using FirstStudent.API.Operations.Domain.Repositories;
using FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace FirstStudent.API.Operations.Infrastructure.Persistence.EFC.Repositories;

/// <summary>Implements student persistence operations.</summary>
/// <param name="context">The database context.</param>
/// <remarks>Author: u202321613.</remarks>
public class StudentRepository(AppDbContext context)
    : BaseRepository<Student>(context), IStudentRepository
{
}
```

## Paso 11. `AssignmentRepository.cs`

- Ruta: `Operations/Infrastructure/Persistence/EFC/Repositories/AssignmentRepository.cs`
- Tipo: Class
- Acción: Crear
- Responsabilidad: Consulta duplicados, familiares en otro bus y ocupación.

```csharp
using Microsoft.EntityFrameworkCore;
using FirstStudent.API.Operations.Domain.Model.Aggregates;
using FirstStudent.API.Operations.Domain.Model.Entities;
using FirstStudent.API.Operations.Domain.Repositories;
using FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace FirstStudent.API.Operations.Infrastructure.Persistence.EFC.Repositories;

/// <summary>Implements assignment persistence operations.</summary>
/// <param name="context">The database context.</param>
/// <remarks>Author: u202321613.</remarks>
public class AssignmentRepository(AppDbContext context)
    : BaseRepository<Assignment>(context), IAssignmentRepository
{
    /// <inheritdoc />
    public Task<bool> ExistsByStudentIdAsync(int studentId,
        CancellationToken cancellationToken = default) =>
        Context.Set<Assignment>().AnyAsync(a => a.StudentId == studentId,
            cancellationToken);

    /// <inheritdoc />
    public Task<bool> ExistsByParentIdInOtherBusAsync(int parentId, int busId,
        CancellationToken cancellationToken = default)
    {
        var query = from assignment in Context.Set<Assignment>()
                    join student in Context.Set<Student>()
                        on assignment.StudentId equals student.Id
                    where student.ParentId == parentId && assignment.BusId != busId
                    select assignment.Id;

        return query.AnyAsync(cancellationToken);
    }

    /// <inheritdoc />
    public Task<int> CountByBusIdAsync(int busId,
        CancellationToken cancellationToken = default) =>
        Context.Set<Assignment>().CountAsync(a => a.BusId == busId,
            cancellationToken);
}
```

## Paso 12. `AssetsContextConfiguration.cs`

- Ruta: `Assets/Infrastructure/Persistence/EFC/Configuration/Extensions/AssetsContextConfiguration.cs`
- Tipo: Static class
- Acción: Crear
- Responsabilidad: Configura Bus, la placa única y la conversión de tipos.

```csharp
using Microsoft.EntityFrameworkCore;
using FirstStudent.API.Assets.Domain.Model.Aggregates;
using FirstStudent.API.Assets.Domain.Model.ValueObjects;

namespace FirstStudent.API.Assets.Infrastructure.Persistence.EFC.Configuration.Extensions;

/// <summary>Configures the Assets persistence model.</summary>
/// <remarks>Author: u202321613.</remarks>
public static class AssetsContextConfiguration
{
    /// <summary>Applies Bus mappings.</summary>
    /// <param name="builder">The model builder.</param>
    public static void ApplyAssetsConfiguration(this ModelBuilder builder)
    {
        builder.Entity<Bus>(entity =>
        {
            entity.HasKey(bus => bus.Id);
            entity.Property(bus => bus.Id).ValueGeneratedOnAdd();

            entity.Property(bus => bus.VehiclePlate)
                .HasConversion(plate => plate.Value, value => new VehiclePlate(value))
                .HasMaxLength(8)
                .IsRequired();

            entity.HasIndex(bus => bus.VehiclePlate).IsUnique();

            entity.Property(bus => bus.FuelTankType)
                .HasConversion<string>()
                .HasMaxLength(1)
                .IsRequired();

            entity.Property(bus => bus.DistrictId).IsRequired();
            entity.Property(bus => bus.TotalSeats).IsRequired();
        });
    }
}
```

## Paso 13. `OperationsContextConfiguration.cs`

- Ruta: `Operations/Infrastructure/Persistence/EFC/Configuration/Extensions/OperationsContextConfiguration.cs`
- Tipo: Static class
- Acción: Crear
- Responsabilidad: Configura Student y Assignment y su relación uno a cero o uno.

```csharp
using Microsoft.EntityFrameworkCore;
using FirstStudent.API.Operations.Domain.Model.Aggregates;
using FirstStudent.API.Operations.Domain.Model.Entities;

namespace FirstStudent.API.Operations.Infrastructure.Persistence.EFC.Configuration.Extensions;

/// <summary>Configures the Operations persistence model.</summary>
/// <remarks>Author: u202321613.</remarks>
public static class OperationsContextConfiguration
{
    /// <summary>Applies Student and Assignment mappings.</summary>
    /// <param name="builder">The model builder.</param>
    public static void ApplyOperationsConfiguration(this ModelBuilder builder)
    {
        builder.Entity<Student>(entity =>
        {
            entity.HasKey(student => student.Id);
            entity.Property(student => student.Id).ValueGeneratedOnAdd();
            entity.Property(student => student.FirstName).IsRequired();
            entity.Property(student => student.LastName).IsRequired();
            entity.Property(student => student.DistrictId).IsRequired();
            entity.Property(student => student.ParentId).IsRequired();
            entity.HasIndex(student => student.ParentId);
        });

        builder.Entity<Assignment>(entity =>
        {
            entity.HasKey(assignment => assignment.Id);
            entity.Property(assignment => assignment.Id).ValueGeneratedOnAdd();
            entity.Property(assignment => assignment.StudentId).IsRequired();
            entity.Property(assignment => assignment.BusId).IsRequired();
            entity.Property(assignment => assignment.AssignedAt)
                .HasColumnType("datetime(6)")
                .IsRequired();

            entity.HasOne<Student>()
                .WithOne()
                .HasForeignKey<Assignment>(assignment => assignment.StudentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(assignment => assignment.StudentId).IsUnique();
            entity.HasIndex(assignment => assignment.BusId);
        });
    }
}
```

## Paso 14. `StudentSeeder.cs`

- Ruta: `Operations/Infrastructure/Persistence/EFC/Configuration/Seeders/StudentSeeder.cs`
- Tipo: Static class
- Acción: Crear
- Responsabilidad: Inserta los diez estudiantes exactos del enunciado si faltan.

```csharp
using Microsoft.EntityFrameworkCore;
using FirstStudent.API.Operations.Domain.Model.Entities;

namespace FirstStudent.API.Operations.Infrastructure.Persistence.EFC.Configuration.Seeders;

/// <summary>Initializes the required student records.</summary>
/// <remarks>Author: u202321613.</remarks>
public static class StudentSeeder
{
    private static readonly (int Id, string FirstName, string LastName,
        int DistrictId, int ParentId)[] students =
    [
        (1, "Emma", "Smith", 1, 101),
        (2, "Liam", "Smith", 1, 101),
        (3, "Olivia", "Johnson", 1, 102),
        (4, "Noah", "Johnson", 1, 102),
        (5, "Ava", "Wilson", 2, 103),
        (6, "James", "Wilson", 2, 103),
        (7, "Sophia", "Anderson", 2, 104),
        (8, "William", "Anderson", 2, 104),
        (9, "Isabella", "Jackson", 3, 105),
        (10, "Lucas", "Jackson", 3, 105)
    ];

    /// <summary>Seeds missing students synchronously.</summary>
    /// <param name="context">The database context.</param>
    public static void Seed(DbContext context)
    {
        foreach (var data in students)
        {
            if (context.Set<Student>().Any(s => s.Id == data.Id)) continue;

            context.Set<Student>().Add(Student.CreateSeed(data.Id, data.FirstName,
                data.LastName, data.DistrictId, data.ParentId));
        }

        context.SaveChanges();
    }

    /// <summary>Seeds missing students asynchronously.</summary>
    /// <param name="context">The database context.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>The asynchronous seeding operation.</returns>
    public static async Task SeedAsync(DbContext context,
        CancellationToken cancellationToken)
    {
        foreach (var data in students)
        {
            if (await context.Set<Student>().AnyAsync(s => s.Id == data.Id,
                    cancellationToken)) continue;

            context.Set<Student>().Add(Student.CreateSeed(data.Id, data.FirstName,
                data.LastName, data.DistrictId, data.ParentId));
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}
```

Punto de control intermedio (PowerShell o Zsh, dentro de la carpeta del proyecto):

```sh
dotnet build
```

Si hay errores, corregir antes de continuar.

## Paso 15. `AppDbContext.cs`

- Ruta: `Shared/Infrastructure/Persistence/EFC/Configuration/AppDbContext.cs`
- Tipo: Class — modificar
- Acción: Reemplazar
- Responsabilidad: Integra ambos contextos, auditoría, relación Bus–Assignment y naming.

```csharp
using EntityFrameworkCore.CreatedUpdatedDate.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using FirstStudent.API.Assets.Domain.Model.Aggregates;
using FirstStudent.API.Assets.Infrastructure.Persistence.EFC.Configuration.Extensions;
using FirstStudent.API.Operations.Domain.Model.Aggregates;
using FirstStudent.API.Operations.Infrastructure.Persistence.EFC.Configuration.Extensions;
using FirstStudent.API.Shared.Domain.Model.Aggregates.Internal;
using FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Configuration.Extensions;

namespace FirstStudent.API.Shared.Infrastructure.Persistence.EFC.Configuration;

/// <summary>Represents the FIRSTstudent database context.</summary>
/// <param name="options">The database context options.</param>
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

        builder.ApplyAssetsConfiguration();
        builder.ApplyOperationsConfiguration();

        ConfigureAudit(builder.Entity<Bus>());
        ConfigureAudit(builder.Entity<Assignment>());

        builder.Entity<Assignment>()
            .HasOne<Bus>()
            .WithMany()
            .HasForeignKey(assignment => assignment.BusId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.UseSnakeCaseNamingConvention();
    }

    private static void ConfigureAudit<T>(EntityTypeBuilder<T> entity)
        where T : AggregateRoot
    {
        var converter = new ValueConverter<DateTimeOffset, DateTime>(
            value => value.UtcDateTime,
            value => new DateTimeOffset(DateTime.SpecifyKind(value, DateTimeKind.Utc)));

        entity.Property(item => item.CreatedAt)
            .HasConversion(converter).HasColumnType("datetime(6)");
        entity.Property(item => item.UpdatedAt)
            .HasConversion(converter).HasColumnType("datetime(6)");
    }
}
```

## Paso 16. `Program.cs`

- Ruta: `Program.cs`
- Tipo: Entry point — modificar
- Acción: Reemplazar
- Responsabilidad: Registra repositorios y seeding; crea el esquema al arrancar.

```csharp
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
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

## Cambios de Program.cs respecto al bloque 2

Imports nuevos:

```diff
+ using FirstStudent.API.Assets.Domain.Repositories;
+ using FirstStudent.API.Assets.Infrastructure.Persistence.EFC.Repositories;
+ using FirstStudent.API.Operations.Domain.Repositories;
+ using FirstStudent.API.Operations.Infrastructure.Persistence.EFC.Configuration.Seeders;
+ using FirstStudent.API.Operations.Infrastructure.Persistence.EFC.Repositories;
```

Dentro de `AddDbContext` se conservan `UseMySQL` y `EnableDetailedErrors`, y se añaden:

```csharp
options.UseSeeding((context, _) => StudentSeeder.Seed(context));
options.UseAsyncSeeding(async (context, _, cancellationToken) =>
    await StudentSeeder.SeedAsync(context, cancellationToken));
```

Después de UnitOfWork se añaden:

```csharp
builder.Services.AddScoped<IBusRepository, BusRepository>();
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<IAssignmentRepository, AssignmentRepository>();
```

Después de `builder.Build()` y antes del middleware se añade:

```csharp
await using (var scope = app.Services.CreateAsyncScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await context.Database.EnsureCreatedAsync();
}
```

Se conservan Scalar, OpenAPI, validación de DefaultConnection, routing, convenciones y excepciones. No se agregan servicios REST todavía; no se usa Migrate ni migraciones junto con EnsureCreated. La base debe estar nueva o tener el esquema compatible; EnsureCreated no actualiza tablas existentes.

## Punto de control final — Windows y macOS

En la carpeta del proyecto, los comandos son idénticos:

```sh
dotnet restore
dotnet build
dotnet run --launch-profile http
```

En Rider, también puedes ejecutar el perfil http. Usa la URL anunciada por consola; visitar `/scalar/v1` y `/openapi/v1.json`. Esperado: API funcional sin endpoints todavía. Si se muestra un puerto distinto, usar ese puerto. En macOS, comprobar MySQL por Workbench o `mysql -h 127.0.0.1 -P 3306 -u root -p` si el cliente está instalado y en PATH. Escribir la contraseña al solicitarla. No ejecutar comandos de instalación innecesarios si MySQL ya está disponible.

### Comprobación SQL (Workbench o cliente mysql en ambos sistemas)

```sql
USE first_student;
SHOW TABLES;
DESCRIBE buses;
DESCRIBE students;
DESCRIBE assignments;
SHOW CREATE TABLE assignments;
SELECT * FROM students ORDER BY id;
SELECT 'buses' AS table_name, COUNT(*) AS total FROM buses
UNION ALL SELECT 'students', COUNT(*) FROM students
UNION ALL SELECT 'assignments', COUNT(*) FROM assignments;
```

Esperado en una base nueva: buses 0, students 10, assignments 0. El nombre de tablas debe ser `buses`, `students`, `assignments`. Confirmar PK autoincremental, vehicle_plate varchar(8) único, fuel_tank_type varchar(1), district_id y total_seats int, student_id único, bus_id indexado y ambas FK con ON DELETE RESTRICT. Assigned_at NOT NULL datetime(6), created_at y updated_at datetime(6) en Bus y Assignment; Student sin auditoría. No hay historial de migraciones. ParentId tiene índice no único, porque puede repetirse entre hermanos.

| Id | FirstName | LastName | DistrictId | ParentId |
|---:|---|---|---:|---:|
| 1 | Emma | Smith | 1 | 101 |
| 2 | Liam | Smith | 1 | 101 |
| 3 | Olivia | Johnson | 1 | 102 |
| 4 | Noah | Johnson | 1 | 102 |
| 5 | Ava | Wilson | 2 | 103 |
| 6 | James | Wilson | 2 | 103 |
| 7 | Sophia | Anderson | 2 | 104 |
| 8 | William | Anderson | 2 | 104 |
| 9 | Isabella | Jackson | 3 | 105 |
| 10 | Lucas | Jackson | 3 | 105 |

Detener y reiniciar la API; repetir `SELECT COUNT(*) AS total_students FROM students;`: debe continuar en 10 si se inició en una base nueva. El Seeder agrega registros faltantes por ID y no sobrescribe registros existentes. No insertar manualmente datos para simular este control. Los valores reales de auditoría se verificarán al crear buses y assignments.

### Problemas y soluciones

| Error | Acción |
|---|---|
| CS0246/CS0101 | Comprobar namespaces, nombres y duplicados. |
| DefaultConnection no configurada | Verificar perfil Development y UserSecretsId propio. |
| Access denied | Revisar contraseña local, host 127.0.0.1 y usuario; no compartir contraseña. |
| Unable to connect | Verificar servicio MySQL y puerto 3306. |
| Table doesn't exist | Revisar estado de first_student; EnsureCreated no actualiza un esquema previo. No borrar BD sin verificar que es desechable. |
| Error de mapeo DateTimeOffset | Revisar ConfigureAudit y contratos de Shared. |
| Nombre de tabla incorrecto | Revisar pluralización de Shared; comprobar SHOW TABLES antes de cambiar. |
| Error de LINQ | Revisar al ejecutar las consultas reales en bloques 4–5. |

## Reutilización

VehiclePlate: mismo formato que UrbanFood. Domain: adaptar atributos y validaciones al enunciado. Repositories: reutilizar la herencia y adaptar consultas. AnyAsync para existencia, CountAsync para capacidad y JOIN para reglas que necesitan datos de dos entidades del mismo contexto. Fluent API: adaptar tipos, índices y relaciones. Seeder: reutilizar algoritmo, sustituir datos. AppDbContext y Program.cs: adaptar las configuraciones y registros de dependencias. No reutilizar datos de estudiantes, reglas de distrito ni límites de capacidad en otros casos sin comprobar el enunciado.

## GitHub — guardar la fotografía de bloque-3

Guardar este archivo `bitácora bloque 3.md` junto a las bitácoras 1 y 2 en la raíz de la solución (donde está el .sln/.slnx). No crear README.md de entrega hasta el bloque 6.

PowerShell:

```powershell
cd D:\apli\firstudent\eb8168u202321613.API
```

macOS Zsh (adaptar ruta real):

```zsh
cd "$HOME/Documents/apli/firstudent/eb8168u202321613.API"
```

En ambas terminales, después de las pruebas satisfactorias:

```sh
git branch --show-current
git status
git add .
git --no-pager diff --cached --stat
git --no-pager diff --cached --check
git --no-pager diff --cached
```

Verificar que se trabaja en main y que no se incluyen credenciales ni archivos personales. Luego:

```sh
git commit -m "feat: implement bus and assignment domain, persistence and student seeding"
git push origin main
git branch bloque-3
git push origin bloque-3
git branch -avv
git status
```

Si bloque-3 ya existe, comprobar su commit antes de modificarla. No alterar ramas bloque-1 y bloque-2. Permanecer en main para el bloque 4.

## Cierre y limitaciones

Bloques 1 y 2 confirmados por el usuario en Windows. Bloque 3: código preparado, pendiente de compilación/ejecución y confirmación de las consultas en el equipo del usuario. La Mac no se ha probado. No se inspeccionó el repositorio local ni se ejecutó .NET en el entorno de elaboración de esta bitácora. Los repositorios específicos se comprobarán realmente en los bloques 4 y 5. Las reglas de capacidad y familia necesitan además la integración de los servicios y la evaluación de concurrencia. No generar el ZIP de entrega todavía.
