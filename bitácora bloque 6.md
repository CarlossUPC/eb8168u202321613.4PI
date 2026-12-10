# Bitácora bloque 6 — FIRSTstudent

**Auditoría final, documentación y entrega | NRC 8168 | u202321613 | .NET 10**

## 1. Objetivo y alcance

Cerrar el ejercicio sin introducir nuevos requisitos. Fuente: apps-web-2.pdf, páginas impresas 1 y 3–6. Los bloques 1–5 son prerrequisitos y contienen los códigos completos para reconstruir FIRSTstudent incluso en macOS sin UrbanFood. Los bloques 1–4 se confirmaron por el estudiante; el bloque 5 se confirmó de forma general. Registrar los resultados concretos de capacidad, concurrencia y regresión antes de marcarlos como verificados. No se ha inspeccionado el repositorio local ni compilado en el entorno del asistente. No confundir resultados esperados con evidencia de ejecución.

Tiempo objetivo del examen: 20 minutos para documentación, auditoría y empaquetado. No agregar CORS, Security ni proyectos de Testing. Las comprobaciones manuales no constituyen un proyecto de Testing.

## 2. Archivos y estructura

En la raíz de la solución, crear `README.md` y `bitácora bloque 6.md` junto a las cinco bitácoras anteriores y el archivo `.sln` (o `.slnx`). Los archivos C# y el `.csproj` permanecen en el proyecto interno `eb8168u202321613.API/`. Revisar comentarios XML, autoría, `.gitignore`, archivos appsettings y perfiles de ejecución. No modificar las entidades, tablas ni Seeder salvo que una comprobación evidencie un defecto.

## 3. Camino de implementación

Auditoría del enunciado → documentación XML → README → compilación limpia → regresión REST y SQL → commit en main → rama bloque-6 → ZIP académico (sin bitácoras) y material de estudio separado.

## 4. Cambios en Program.cs

No se agregan, modifican ni eliminan líneas de Program.cs respecto al bloque 5. Mantener su versión completa allí documentada: AddRouting, AddControllers con la convención kebab-case, AddProblemDetails, AddOpenApi, DefaultConnection, AddDbContext con UseMySQL y seeding, registros scoped de repositorios, servicios, UnitOfWork y ACL, EnsureCreatedAsync, UseExceptionHandler, MapOpenApi, MapScalarApiReference, UseHttpsRedirection, MapControllers y Run. No agregar migraciones a un esquema gestionado con EnsureCreatedAsync. Verificar que la cadena se obtiene de la configuración, no de una contraseña escrita en código. No aplicar cambios a ciegas si el programa funciona.

## 5. Autoría y calidad

En Rider, Replace in Files (buscar la acción por nombre si cambia el keymap): buscar `Author: u202321613.` y sustituir por `Author: NOMBRES Y APELLIDOS COMPLETOS.` en archivos `*.cs` de FIRSTstudent. Revisar la vista previa y conservar los tags `<remarks>`; completar los que falten en clases y métodos relevantes. No sustituir el código de estudiante en todos los archivos: debe conservarse en el nombre de la solución y README. No inventar nombres. El `.csproj` debe conservar `<GenerateDocumentationFile>true</GenerateDocumentationFile>`. Revisar advertencias CS1591 y documentar los miembros públicos pertinentes (summary, param, returns, remarks). En macOS usar la misma acción de Rider. La rúbrica exige nomenclatura inglesa, comentarios XML y buenas prácticas, no un número explícito de advertencias; cero advertencias es nuestro objetivo de calidad.

## 6. README.md completo

Crear el archivo en la raíz de la solución. Reemplazar YOUR_FULL_NAME con los nombres y apellidos reales. El README no se exige explícitamente en FIRSTstudent, pero lo incluimos para reproducibilidad. El código de los otros archivos está en las bitácoras 1–5.

````markdown
# FIRSTstudent Platform API

## Overview

FIRSTstudent Platform API is a RESTful backend for school bus registration and student assignments. It enforces vehicle plate uniqueness, valid bus configuration, student assignment uniqueness, family grouping and bus seating capacity.

## Architecture

The application follows Domain-Driven Design, layered architecture, CQRS and the Anti-Corruption Layer pattern.

- **Assets:** manages buses and exposes bus capacity through its public facade.
- **Operations:** manages students and assignments and consumes the Assets facade through an ACL.
- **Shared:** provides common repositories, unit of work, result handling, auditing and naming conventions.

## Technologies

- C# and .NET 10 / ASP.NET Core
- Entity Framework Core and MySQL Connector/NET
- OpenAPI and Scalar
- Humanizer
- EntityFrameworkCore.CreatedUpdatedDate

## API endpoints

| Method | Route | Success status |
| --- | --- | --- |
| POST | `/api/v1/buses` | 201 Created |
| GET | `/api/v1/buses/{id}` | 200 OK |
| POST | `/api/v1/buses/{busId}/assignments` | 201 Created |

### Register a bus

```json
{
  "vehiclePlate": "ABC-1234",
  "fuelTankType": "A",
  "districtId": 1,
  "totalSeats": 20
}
```

### Register an assignment

Send the request to `/api/v1/buses/{busId}/assignments` using an existing bus identifier.

```json
{
  "studentId": 1
}
```

The assignment timestamp is generated automatically in UTC. Audit timestamps are stored internally and excluded from public responses.

## Getting started

### Prerequisites

- .NET 10 SDK
- Running MySQL Server with permissions to create the `first_student` schema and its tables
- JetBrains Rider or another compatible IDE (optional)

### Database configuration

From the solution root, enter the project directory:

```sh
cd eb8168u202321613.API
```

If the project does not already have a UserSecretsId, initialize it:

```sh
dotnet user-secrets init
```

Configure the local connection string (replace `YOUR_PASSWORD` locally; adjust the user and port if necessary):

```sh
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=127.0.0.1;Port=3306;Database=first_student;User=root;Password=YOUR_PASSWORD"
```

Do not commit database credentials. The application uses the Development environment for local User Secrets. On a new schema, EF Core creates the tables automatically using EnsureCreatedAsync; UseSeeding and UseAsyncSeeding insert the ten required students without duplicating their identifiers on subsequent starts. EnsureCreatedAsync does not migrate an existing incompatible schema.

### Build and run

```sh
dotnet restore
dotnet build
dotnet run --launch-profile http
```

Use the HTTP address printed in the terminal. Append `/scalar/v1` for Scalar and `/openapi/v1.json` for the OpenAPI document. If the HTTPS launch profile is available, run `dotnet run --launch-profile https` instead and use the HTTPS address printed in the terminal. Trust the local development certificate if necessary.

## Academic context

Practice solution for the Web Applications final examination case FIRSTstudent (2025-10). The historical .NET 9 requirement was adapted to .NET 10 for this practice. No additional student or assignment endpoints are included.

## Authorship

- Author: YOUR_FULL_NAME
- Student code: u202321613
- NRC: 8168
- Course: 1ASI0730 – Web Applications
````

## 7. Comprobaciones de compilación y arranque

Windows (PowerShell):
```powershell
cd D:\apli\firstudent\eb8168u202321613.API
dotnet clean
dotnet restore
dotnet build --no-incremental
cd .\eb8168u202321613.API
dotnet run --launch-profile http
```
macOS (Zsh; adaptar ruta a la elegida en bloque 1):
```zsh
cd ~/apli/firstudent/eb8168u202321613.API
dotnet clean
dotnet restore
dotnet build --no-incremental
cd eb8168u202321613.API
dotnet run --launch-profile http
```
Usar la dirección real que muestre la consola. Objetivo: 0 errores y 0 advertencias, Scalar y `/openapi/v1.json` accesibles. Para comprobar HTTPS, detener HTTP, verificar el perfil `https` en Properties/launchSettings.json y ejecutar `dotnet dev-certs https --trust` si hace falta y `dotnet run --launch-profile https`. Usar la URL real del log. No ejecutar ambas instancias en el mismo puerto. Si no existe perfil HTTPS, documentar la limitación y configurar el perfil de desarrollo antes de una entrega que exija HTTPS.

Verificar que no quede una variable de entorno del esquema de capacidad. Windows: `Test-Path Env:ConnectionStrings__DefaultConnection`; si es la variable temporal de la prueba, `Remove-Item Env:ConnectionStrings__DefaultConnection`. macOS: `unset ConnectionStrings__DefaultConnection` si corresponde. No eliminar variables ajenas. Confirmar que el User Secret apunta a first_student sin mostrar contraseñas en capturas.

## 8. Regresión funcional

Usar los IDs reales de los dos buses. Los resultados siguientes son esperados si el bloque 5 se ejecutó en el orden indicado. No repetir POST exitosos si ya fueron registrados.

| Prueba | Datos | Esperado |
| --- | --- | --- |
| GET bus 1 y 2 | IDs reales | 200, sin auditoría |
| GET inexistente | 999999 | 404 |
| POST bus duplicado | ABC-1234, tanque A, distrito 1, 20 asientos | 409 |
| POST bus inválido | GHI-9012, tanque E, distrito 1, 20 asientos | 400 |
| POST assignment duplicada | studentId 1, bus 2 | 409 |
| POST assignment inexistente | studentId 999999, bus 1 | 404 |
| POST assignment inválida | studentId 0, bus 1 | 400 |

La prueba de agrupación familiar requiere estudiante aún no asignado con un hermano ya asignado: revisar las pruebas del bloque 5 (Liam en bus 2 antes de asignarlo al bus 1; Noah en bus 1 antes de asignarlo al bus 2). No repetirlas una vez que ambos tengan asignación porque se activa primero la unicidad. Si faltan evidencias, usar el esquema de prueba independiente del bloque 5, no modificar el Seeder ni los datos principales. Para capacidad, comprobar 20 asignaciones exitosas y rechazo del estudiante 21 con detalle `The bus has no available seats.` en `first_student_capacity_test`. Concurrencia es una mejora adicional: marcarla comprobada solo con una prueba de solicitudes simultáneas y consulta posterior. No es un requisito explícito del examen.

## 9. Auditoría de MySQL

```sql
USE first_student;
SELECT 'buses' AS table_name, COUNT(*) AS total FROM buses
UNION ALL SELECT 'students', COUNT(*) FROM students
UNION ALL SELECT 'assignments', COUNT(*) FROM assignments;

SELECT a.id, s.id AS student_id, s.first_name, s.last_name,
       s.parent_id, b.id AS bus_id, b.vehicle_plate,
       a.assigned_at, a.created_at, a.updated_at
FROM assignments a
JOIN students s ON s.id = a.student_id
JOIN buses b ON b.id = a.bus_id
ORDER BY a.id;

SELECT s.parent_id, COUNT(DISTINCT a.bus_id) AS bus_count
FROM assignments a JOIN students s ON s.id = a.student_id
GROUP BY s.parent_id HAVING COUNT(DISTINCT a.bus_id) > 1;

SELECT student_id, COUNT(*) AS assignment_count
FROM assignments GROUP BY student_id HAVING COUNT(*) > 1;

SELECT b.id, b.total_seats, COUNT(a.id) AS assigned_students
FROM buses b LEFT JOIN assignments a ON a.bus_id = b.id
GROUP BY b.id, b.total_seats HAVING COUNT(a.id) > b.total_seats;

SELECT id FROM buses WHERE created_at IS NULL OR updated_at IS NULL;
SELECT id FROM assignments WHERE assigned_at IS NULL
    OR created_at IS NULL OR updated_at IS NULL;
```
Esperado: 2 buses, 10 students, 4 assignments (si se siguió el plan de pruebas); las consultas de inconsistencias y auditoría nula deben devolver cero filas. Reiniciar y confirmar persistencia. No alterar datos para forzar esos conteos si se ejecutaron pruebas adicionales válidas. La consulta de sobrecapacidad en la base principal no sustituye la prueba de frontera.

## 10. Matriz de cumplimiento y rúbrica

| Criterio | Máximo | Evidencia a conservar |
| --- | ---: | --- |
| C01 Building y ejecución | 2 | Build final y API accesible |
| C02 First Endpoint | 4 | POST/GET buses, errores, persistencia y OpenAPI |
| C03 Second Endpoint | 4 | POST assignments, errores, persistencia y OpenAPI |
| C04 Business Rules | 4 | Formato, unicidad, distritos, tanque, rango de asientos, familia, capacidad, seeding y auditoría |
| C05 Code Organization | 2 | Assets, Operations, Shared; DDD, capas, CQRS y ACL |
| C06 Code Quality | 3 | XML en inglés, autoría, excepciones, lógica y responsabilidades |
| C07 Naming Standards | 1 | Inglés, PascalCase/camelCase, snake_case plural, kebab-case |
| Total | 20 | Objetivo, no nota oficial |

Restricciones 1 y 2: adaptación a .NET 10 y NRC 8168 de práctica (original .NET 9/NRC 4395). Restricciones 3–12: componentes y persistencia implementados; confirmar auditoría de Assignment. Restricciones 13–15: autoría/XML por completar, OpenAPI y manejo de excepciones implementados. Restricciones 16–17: empaquetado pendiente de auditoría y entrega formal no aplicable al repaso. No se requiere coincidencia de distritos ni entidad Parent. No se implementan endpoints adicionales. El enunciado presenta dos patrones de nombre ZIP contradictorios: indicación 2 `eb<NRC>u<código-estudiante>.zip` y restricción 16 `upc-pre-202402-si730-<sección>-eb-u<código-estudiante>.zip`. Para práctica se usa `eb8168u202321613.zip`; durante evaluación prevalece la instrucción vigente del docente.

## 11. GitHub (Windows y macOS)

Regresar a la raíz de la solución, no a la carpeta interna. Guardar README.md y esta bitácora. Confirmar rama main y revisar archivos antes de agregar/confirmar.
```sh
git branch --show-current
git status --short
git add .
git --no-pager diff --cached --stat
git --no-pager diff --cached --check
git --no-pager diff --cached
```
Verificar que no se incluyan credenciales, archivos de usuario, bin, obj o .idea. No mostrar diffs con contraseñas en el chat. Revisar que .gitignore cubra artefactos generados. Después:
```sh
git commit -m "docs: finalize FirstStudent documentation and audit"
git push origin main
git branch bloque-6
git push origin bloque-6
git branch -avv
git status
```
Si bloque-6 ya existe, revisar sus commits y no sobrescribirlo sin comprobar. Las ramas bloque-1 a bloque-5 se conservan como fotografías históricas.

## 12. Empaquetado desde el repositorio local

Solo después de la auditoría y commit final. Desde la raíz, con el árbol limpio, usar Git archive (Windows y macOS) para empaquetar exclusivamente archivos versionados del proyecto, sin las bitácoras de estudio que están en la raíz. Confirmar el nombre de la solución y que README.md y .gitignore estén versionados. Si usa `.slnx`, reemplazar `.sln` en el comando.
```sh
git archive --format=zip --output=../eb8168u202321613.zip HEAD eb8168u202321613.API.sln eb8168u202321613.API README.md .gitignore
```
Si .gitignore no está versionado, agregarlo y confirmar antes de empaquetar. Revisar el ZIP al abrirlo y, de ser posible, extraer en un directorio temporal para probar build; al ejecutar, configurar la conexión local de forma segura. Git archive solo incluye archivos versionados: si algún archivo necesario está sin commit, no se incluirá. Revisar que no haya archivos temporales o secretos previamente versionados. No incluir dumps de MySQL ni bases de datos de prueba. La guía integral y el ZIP de estudio se consolidan por separado después de confirmar auditoría, a partir de las bitácoras y, preferiblemente, el ZIP local real o el repositorio final. No se afirma que una reconstrucción sea copia exacta del proyecto local sin comprobarla.

## 13. Qué reutilizar y cierre

Reutilizar la matriz de requisitos, revisión XML, procedimiento de compilación, consultas de auditoría adaptadas, estructura del README, estrategia de ramas y empaquetado. Para otro caso, adaptar el esquema, endpoints, nombres, datos y requisitos. No copiar reglas de familia o capacidad si no corresponden. Los dos primeros bloques aportan infraestructura general y los siguientes son patrones adaptables. Respetar recursos autorizados en el examen real.

Checklist: autoría real, README, build, tres operaciones, reglas negativas y positivas, capacidad (prueba aislada), auditoría y persistencia, credenciales excluidas, commit final y rama bloque-6, ZIP revisado. Concurrencia: registrar estado real por separado. Mantener las cinco bitácoras previas junto con esta sexta en GitHub.
