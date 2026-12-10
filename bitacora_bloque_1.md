# Bitácora bloque 1 — FIRSTstudent

## 1. Objetivo y alcance

Preparar una solución ASP.NET Core Web API independiente de UrbanFood, restaurar sus dependencias, configurar la conexión local a MySQL mediante User Secrets y habilitar OpenAPI y Scalar. Este bloque no implementa entidades, tablas, reglas de negocio ni endpoints.

| Dato | Configuración |
|---|---|
| Caso | FIRSTstudent |
| Solution y Project | `eb8168u202321613.API` |
| Namespace raíz | `FirstStudent.API` |
| Framework | .NET 10 (`net10.0`) |
| Lenguaje | C# 14 (predeterminado en .NET 10) |
| IDE | JetBrains Rider |
| Base de datos | MySQL, esquema `first_student` |
| Terminal Windows | PowerShell |
| Terminal macOS | Zsh |
| Documentación REST | OpenAPI + Scalar |
| Rama de referencia | `bloque-1` |

El enunciado histórico solicita .NET 9 y NRC 4395. Para esta práctica se acordó .NET 10 y NRC 8168, con código u202321613. La infraestructura y las versiones de los paquetes se toman del UrbanFood que desarrollamos anteriormente, no de una búsqueda de versiones más recientes.

## 2. Estructura y cambios del bloque

En Windows la carpeta de la solución es:

```text
D:\apli\firstudent\eb8168u202321613.API
```

La separación mediante la carpeta `firstudent` evita mezclar este proyecto con UrbanFood. La estructura esperada es:

```text
firstudent/
└── eb8168u202321613.API/              # Raíz de la solución y del repositorio
    ├── eb8168u202321613.API.slnx      # O .sln, según el formato creado por Rider
    ├── .gitignore
    ├── bitácora bloque 1.md           # Este documento, no el README de entrega
    └── eb8168u202321613.API/          # Proyecto ASP.NET Core
        ├── eb8168u202321613.API.csproj
        ├── Program.cs
        ├── appsettings.json
        ├── appsettings.Development.json
        └── Properties/
            └── launchSettings.json
```

| Ruta relativa a la raíz de la solución | Acción | Responsabilidad |
|---|---|---|
| `eb8168u202321613.API/eb8168u202321613.API.csproj` | Modificar | Framework, namespace, documentación XML, NuGet |
| `eb8168u202321613.API/Program.cs` | Reemplazar | Registro de servicios, configuración y pipeline HTTP |
| `eb8168u202321613.API/appsettings.json` | Conservar o adaptar | Logging y configuración general sin credenciales |
| `eb8168u202321613.API/appsettings.Development.json` | Conservar o adaptar | Configuración de desarrollo |
| `eb8168u202321613.API/Properties/launchSettings.json` | Conservar y verificar | Perfiles, puertos y entorno Development |
| `.gitignore` | Crear o revisar | Exclusión de archivos locales y compilados |
| `bitácora bloque 1.md` | Crear | Registro técnico de este bloque |
| `Controllers/`, `WeatherForecast.cs`, archivo `.http` de ejemplo (dentro del proyecto) | Eliminar si existen | Retirar código generado que no pertenece al negocio |

Todavía no se crean `Assets/`, `Operations/` ni `Shared/`. El `README.md` de entrega se redactará en el bloque 6. Los User Secrets se guardan fuera del repositorio; el identificador `UserSecretsId` sí queda en el `.csproj`.

## 3. Camino de implementación

```text
Crear solución y proyecto Web API
    ↓
Configurar .csproj y restaurar NuGet
    ↓
Eliminar archivos de ejemplo
    ↓
Configurar appsettings y User Secrets
    ↓
Configurar Program.cs
    ↓
Compilar → Ejecutar → Comprobar Scalar y OpenAPI
    ↓
Guardar punto de control en GitHub
```

## 4. Reconstrucción desde cero en macOS (Zsh)

Estos pasos no requieren tener archivos de UrbanFood ni de FIRSTstudent guardados previamente. Si ya clonaste la rama `bloque-1`, no vuelvas a crear la solución: abre la carpeta clonada en Rider, restaura NuGet y configura tus User Secrets locales siguiendo el apartado 7.

### 4.1. Entorno

Instala JetBrains Rider y el SDK de .NET 10 si no están disponibles. Descarga el SDK, no solamente el Runtime, desde [Microsoft](https://dotnet.microsoft.com/en-us/download/dotnet/10.0). Selecciona Arm64 para Apple Silicon o x64 para Intel. Instala MySQL Server si no está disponible; MySQL Workbench es opcional para las comprobaciones de base de datos posteriores. Puedes utilizar los [descargables oficiales de MySQL](https://dev.mysql.com/downloads/mysql/).

```zsh
uname -m
dotnet --version
dotnet --list-sdks
git --version
```

`dotnet --version` debe seleccionar un SDK compatible con `net10.0`. No se requiere reinstalar herramientas que ya funcionen.

### 4.2. Crear una solución independiente

Ruta propuesta en macOS (puedes cambiarla): `~/Documents/apli/firstudent/eb8168u202321613.API`.

**Mediante Rider:** New Solution → ASP.NET Core Web API → nombre `eb8168u202321613.API` → Framework .NET 10 → Controllers → sin autenticación → Create. Usa la carpeta `firstudent` como ubicación padre, verificando que solución y proyecto queden separados como en el árbol anterior.

**Alternativa mediante terminal (no repetir si ya creaste el proyecto en Rider):**

```zsh
mkdir -p "$HOME/Documents/apli/firstudent/eb8168u202321613.API"
cd "$HOME/Documents/apli/firstudent/eb8168u202321613.API"

dotnet new sln -n eb8168u202321613.API
dotnet new webapi -n eb8168u202321613.API --framework net10.0 --use-controllers
dotnet sln add ./eb8168u202321613.API/eb8168u202321613.API.csproj
```

Abre la solución resultante (`.slnx` o `.sln`) en Rider. Continúa con los archivos completos del apartado 5 antes de compilar. En .NET 10 el formato predeterminado de solución puede ser `.slnx`.

### 4.3. Eliminar los archivos de ejemplo y preparar Git

Desde la raíz de la solución, y solo si se trata del proyecto nuevo de este bloque:

```zsh
rm -f ./eb8168u202321613.API/WeatherForecast.cs
rm -f ./eb8168u202321613.API/Controllers/WeatherForecastController.cs
rm -f ./eb8168u202321613.API/eb8168u202321613.API.http
rmdir ./eb8168u202321613.API/Controllers 2>/dev/null || true

if [ ! -f .gitignore ]; then
    dotnet new gitignore
fi
```

La eliminación anterior se limita a los archivos de ejemplo, no a Controllers reales. Alternativamente, elimínalos desde Rider. La carpeta `Controllers` solo se elimina si está vacía.

## 5. Archivos de configuración completos

Las rutas de esta sección son relativas a la carpeta interna del proyecto, que contiene el `.csproj`. El código es válido tanto para Windows como para macOS.

### 5.1. `eb8168u202321613.API.csproj`

**Tipo:** archivo de proyecto MSBuild. **Acción:** reemplazar el contenido en un proyecto recién creado, antes de inicializar User Secrets. Si ya configuraste User Secrets, conserva el `UserSecretsId` propio de este proyecto en `PropertyGroup`.

```xml
<Project Sdk="Microsoft.NET.Sdk.Web">

    <PropertyGroup>
        <TargetFramework>net10.0</TargetFramework>
        <Nullable>enable</Nullable>
        <ImplicitUsings>enable</ImplicitUsings>
        <RootNamespace>FirstStudent.API</RootNamespace>
        <GenerateDocumentationFile>true</GenerateDocumentationFile>
    </PropertyGroup>

    <ItemGroup>
        <PackageReference Include="EntityFrameworkCore.CreatedUpdatedDate" Version="8.0.0" />
        <PackageReference Include="Humanizer" Version="3.0.10" />
        <PackageReference Include="Microsoft.AspNetCore.OpenApi" Version="10.0.14" />
        <PackageReference Include="Microsoft.EntityFrameworkCore" Version="10.0.13" />
        <PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="10.0.13">
            <PrivateAssets>all</PrivateAssets>
            <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
        </PackageReference>
        <PackageReference Include="MySql.EntityFrameworkCore" Version="10.0.12" />
        <PackageReference Include="Scalar.AspNetCore" Version="2.18.3" />
    </ItemGroup>

</Project>
```

| NuGet | Versión | Finalidad |
|---|---|---|
| EntityFrameworkCore.CreatedUpdatedDate | 8.0.0 | Auditoría automática (se utiliza desde el bloque 2/3) |
| Humanizer | 3.0.10 | Pluralización y convenciones de nombres |
| Microsoft.AspNetCore.OpenApi | 10.0.14 | Generación de documentación OpenAPI |
| Microsoft.EntityFrameworkCore | 10.0.13 | ORM y persistencia |
| Microsoft.EntityFrameworkCore.Design | 10.0.13 | Herramientas de diseño de EF Core |
| MySql.EntityFrameworkCore | 10.0.12 | Proveedor MySQL para EF Core |
| Scalar.AspNetCore | 2.18.3 | Visualización y pruebas de la API |

Rider: clic derecho sobre el proyecto → Edit Project File. Guarda y ejecuta `dotnet restore`. No se agregan Cortex.Mediator, paquetes de Security ni otros componentes que este caso no requiere.

### 5.2. `appsettings.json`

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

### 5.3. `appsettings.Development.json`

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

### 5.4. `Program.cs` — versión completa al finalizar el bloque

```csharp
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
```

### 5.5. `Properties/launchSettings.json`

Conservar el archivo generado por Rider si ya funciona. Debe existir un perfil de lanzamiento `http` con `commandName` igual a `Project` y `ASPNETCORE_ENVIRONMENT` igual a `Development`. Los puertos dependen del proyecto y no tienen que coincidir con UrbanFood. Si faltara el archivo al reconstruir desde cero, este es un ejemplo completo mínimo para la práctica (puerto 5047 elegido como referencia, no como puerto confirmado):

```json
{
  "profiles": {
    "http": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": false,
      "applicationUrl": "http://localhost:5047",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    },
    "https": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": false,
      "applicationUrl": "https://localhost:7047;http://localhost:5047",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
```

Si hay conflicto de puertos, detén la otra aplicación o cambia los puertos de este perfil. No es necesario sobrescribir el archivo generado para usar los del ejemplo.

## 6. Registro de cambios de Program.cs (respecto al proyecto recién creado)

Esta sección se mantendrá en las bitácoras de todos los bloques, incluso si no hay cambios.

| Acción | Código o componente | Motivo |
|---|---|---|
| Añadir | `using Scalar.AspNetCore;` | Habilitar la extensión de Scalar |
| Añadir | `AddRouting` con `LowercaseUrls = true` | Generación de URLs en minúsculas; el kebab-case se completará en Shared |
| Conservar | `AddControllers()` | Registrar Controllers REST |
| Añadir | `AddProblemDetails()` | Preparar respuestas estándar de error |
| Conservar o añadir | `AddOpenApi()` | Registrar documentación OpenAPI |
| Añadir | `GetConnectionString("DefaultConnection")` | Recuperar configuración local |
| Añadir | `if (string.IsNullOrWhiteSpace(connectionString))` | Detener el arranque si falta la cadena de conexión |
| Añadir | `app.UseExceptionHandler()` | Gestionar excepciones no controladas del pipeline HTTP |
| Conservar/adaptar | `app.MapOpenApi()` | Exponer el JSON de OpenAPI |
| Añadir | `app.MapScalarApiReference()` | Exponer Scalar |
| Conservar | `app.UseHttpsRedirection()` | Redirigir a HTTPS cuando haya un puerto HTTPS configurado |
| Conservar | `app.MapControllers()` y `app.Run()` | Exponer Controllers y arrancar la aplicación |
| Retirar si existe | Swagger u otro código de ejemplo no utilizado | Mantener Scalar como interfaz elegida |
| Adaptar | Condición de exposición de OpenAPI del template | En esta práctica se mapean OpenAPI y Scalar sin condicionar al entorno |

El `Program.cs` de este bloque **no** registra `AddDbContext`, repositorios, Unit of Work, seeding ni servicios de negocio. Tampoco ejecuta `EnsureCreatedAsync()`. Esas integraciones se incorporarán a medida que existan sus clases. La lectura de la cadena de conexión no prueba que el servidor MySQL acepte las credenciales. El middleware HTTP tampoco captura excepciones que ocurren antes de construir o arrancar el pipeline.

## 7. Configurar MySQL y User Secrets en ambos sistemas

Utiliza un servidor MySQL local disponible, normalmente en el puerto 3306. La base `first_student` no debe crearse manualmente para esta práctica; EF Core la inicializará en el bloque 3.

El valor `TU_PASSWORD` es un marcador: sustitúyelo localmente por tu contraseña correcta, nunca lo publiques. Si contiene caracteres especiales que interfieren con el shell o con la cadena de conexión, utiliza las reglas de escape correspondientes; no compartas la contraseña en capturas. El comando con contraseña literal puede quedar en el historial de la terminal. User Secrets es un mecanismo local de desarrollo, no un almacén cifrado de producción.

### Windows — PowerShell

```powershell
cd D:\apli\firstudent\eb8168u202321613.API\eb8168u202321613.API
Get-ChildItem *.csproj

dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=127.0.0.1;Port=3306;Database=first_student;User=root;Password=TU_PASSWORD"

dotnet user-secrets list |
    Select-String -Pattern "^ConnectionStrings:DefaultConnection\s*=" -Quiet
```

Resultado esperado de la última comprobación: `True`.

### macOS — Zsh

```zsh
cd "$HOME/Documents/apli/firstudent/eb8168u202321613.API/eb8168u202321613.API"
ls *.csproj

dotnet user-secrets init
dotnet user-secrets set 'ConnectionStrings:DefaultConnection' 'Server=127.0.0.1;Port=3306;Database=first_student;User=root;Password=TU_PASSWORD'

if dotnet user-secrets list | grep -q '^ConnectionStrings:DefaultConnection[[:space:]]*='; then
    echo 'Connection configured: True'
else
    echo 'Connection configured: False'
fi
```

Adapta la ruta si escogiste otra ubicación o clonaste el repositorio. `dotnet user-secrets init` conserva un ID existente; en un proyecto nuevo genera uno. No copies el UserSecretsId de UrbanFood. Si clonas FIRSTstudent en otra máquina, conserva el ID de FIRSTstudent y establece allí el secreto local correspondiente: los valores no se transfieren con GitHub.

Usa `Development` para que `WebApplication.CreateBuilder(args)` cargue los User Secrets automáticamente. Si usas otro usuario de MySQL, sustituye `root` por el usuario local con los permisos necesarios.

## 8. Compilación y pruebas del bloque

### Windows — PowerShell

Desde la raíz de la solución:

```powershell
cd D:\apli\firstudent\eb8168u202321613.API
dotnet --version
dotnet --list-sdks

if (-not (Test-Path .gitignore)) {
    dotnet new gitignore
}

dotnet restore
dotnet build

cd .\eb8168u202321613.API
dotnet run --launch-profile http
```

### macOS — Zsh

Desde la raíz de la solución:

```zsh
cd "$HOME/Documents/apli/firstudent/eb8168u202321613.API"
dotnet restore
dotnet build

cd ./eb8168u202321613.API
dotnet run --launch-profile http
```

En ambos sistemas puedes ejecutar desde el botón Run de Rider usando el perfil `http`. La compilación debe concluir con cero errores; el objetivo es también cero advertencias.

### Verificaciones en el navegador

Usa el puerto real que indique `Now listening on:`. Ejemplo para el puerto 5047:

- `http://localhost:5047/scalar/v1`: debe cargar Scalar, sin operaciones todavía.
- `http://localhost:5047/openapi/v1.json`: debe mostrar el documento OpenAPI con `"paths": {}`.

Opcionalmente, desde otra terminal, comprobar los códigos HTTP en macOS:

```zsh
curl -i http://localhost:5047/scalar/v1
curl -i http://localhost:5047/openapi/v1.json
```

Equivalente Windows:

```powershell
curl.exe -i http://localhost:5047/scalar/v1
curl.exe -i http://localhost:5047/openapi/v1.json
```

Resultado esperado: HTTP 200 para ambas URLs cuando se ejecuta el perfil HTTP sin redirección activa. Si se configura HTTPS y se recibe una redirección, utiliza la URL HTTPS de la consola. Para confiar en el certificado local cuando corresponda, `dotnet dev-certs https --trust`. No agregues endpoints de prueba solamente para llenar Scalar.

### Estado de la comprobación

| Comprobación | Estado al redactar |
|---|---|
| Configuración del SDK, NuGet, archivos base, User Secrets, .gitignore, build, Scalar y OpenAPI | Checklist del bloque marcado como completado por el usuario |
| Salida exacta de la compilación y puerto de FIRSTstudent | No adjuntados en este momento |
| Autenticación real en MySQL | Pendiente del bloque 3 |
| Creación del esquema, tablas y StudentSeeder | Pendiente del bloque 3 |
| Reglas de negocio y endpoints | Pendiente de bloques 3–5 |

La reconstrucción en macOS está documentada, pero no fue ejecutada en un Mac en esta etapa.

## 9. Errores habituales y soluciones

| Error o situación | Solución |
|---|---|
| NETSDK1045 | Instalar o seleccionar el SDK .NET 10; verificar `dotnet --list-sdks` |
| CS1591 en WeatherForecast | Eliminar los archivos de ejemplo; mantener la documentación XML habilitada |
| Database connection string is not configured | Verificar el nombre exacto `ConnectionStrings:DefaultConnection`, UserSecretsId y entorno Development; la condición debe ser `if (string.IsNullOrWhiteSpace(connectionString))` |
| Address already in use | Detener UrbanFood u otro proceso que utilice ese puerto, o cambiar el perfil |
| Scalar no muestra endpoints | Es normal en este bloque: todavía no existen Controllers |
| MySQL no muestra first_student | Es normal en este bloque: aún no registramos DbContext ni creamos las tablas |
| Warning de redirección HTTPS sin puerto HTTPS | Puede aparecer en el perfil solo HTTP; para probar HTTPS usa el perfil correspondiente y un certificado local válido |
| Git diff queda en (END) | Pulsar `q`, o ejecutar `git --no-pager diff` |

## 10. Reutilización para futuros ejercicios

| Elemento | Reutilización | Adaptación |
|---|---|---|
| `.csproj` | Alta | Nombre, RootNamespace, paquetes y versiones según enunciado; nuevo UserSecretsId en proyectos independientes |
| `Program.cs` inicial | Alta | Agregar servicios, ORM, convenciones o middleware cuando corresponda |
| `appsettings.json` y `appsettings.Development.json` | Alta | Ajustar logging y configuración no sensible |
| OpenAPI y Scalar | Directa si se permiten | Mantener el mecanismo de documentación exigido por el docente |
| User Secrets | Procedimiento reutilizable | Cambiar esquema, servidor, usuario y contraseña local; no copiar secretos |
| `launchSettings.json` | Alta | Puerto y perfil local |
| `.gitignore` | Alta | Revisar archivos propios del entorno |
| Compilación y pruebas iniciales | Directa | Ajustar rutas y puerto |

No existe todavía lógica de negocio que copiar. Las versiones de paquetes son las acordadas para nuestra práctica, no una obligación universal. La reutilización durante una evaluación real está sujeta a los recursos que el docente autorice.

## 11. Guardar el bloque en GitHub

Esta bitácora se guarda en la raíz de la solución, junto al archivo `.slnx` o `.sln`, con el nombre `bitácora bloque 1.md`. El README de entrega (`README.md`) se reserva para el bloque 6.

Usaremos una rama `main` que avance con el desarrollo y ramas independientes como fotografías de cada bloque terminado. Git no admite espacios en nombres de ramas, por eso se utiliza `bloque-1`, no `BLOQUE 1`.

Crea un repositorio independiente de UrbanFood en GitHub (preferiblemente privado), sin inicializarlo con README, licencia o .gitignore si ya tienes los archivos locales. Si el repositorio local o remoto ya está configurado, omite su inicialización y comprueba `git remote -v` para no subir FIRSTstudent al repositorio de UrbanFood.

Desde la raíz de la solución (mismos comandos Git en PowerShell y Zsh):

```bash
git status
```

Si todavía no es un repositorio Git, ejecuta `git init`. Si aún no tienes `origin`, conecta la URL real de tu repositorio FIRSTstudent:

```bash
git remote add origin https://github.com/TU_USUARIO/TU_REPOSITORIO_FIRSTSTUDENT.git
```

Verifica que `.gitignore` excluya `bin/`, `obj/`, `.idea/`, `.vs/`, `*.user`, archivos temporales y cualquier archivo local que contenga credenciales. Si generaste el `.gitignore` con .NET, completa las exclusiones que falten. No borres entradas necesarias.

Con los archivos del bloque y esta bitácora guardados, estando en `main` (o en la rama inicial de un repositorio nuevo que renombrarás a `main`):

```bash
git branch -M main
git status --short
git add .
git --no-pager diff --cached --stat
git diff --cached --check
git --no-pager diff --cached
```

Revisa el diff localmente antes de continuar. Comprueba que no se incluyan contraseñas y que el repositorio sea el correcto. Después:

```bash
git commit -m "chore: initialize FirstStudent project setup"
git push -u origin main

git branch bloque-1
git push origin bloque-1

git status
git branch -avv
```

Estos comandos crean la rama `bloque-1` en el mismo commit que `main` sin cambiar de rama. Si ya existe, no la sobrescribas ni utilices force push: comprueba primero a qué commit apunta con `git log -1 bloque-1`. Si ya subiste el código antes de guardar la bitácora, puedes hacer un commit adicional de documentación antes de crear la rama. Si ya habías creado la rama, revisa si corresponde actualizarla por fast-forward para incluir esta bitácora, sin mezclar bloques posteriores.

En GitHub, selecciona `bloque-1` en el selector de ramas y abre `bitácora bloque 1.md`. GitHub no muestra automáticamente este archivo como README principal, pero sí lo renderiza al abrirlo. Continuaremos desarrollando en `main`; cada nuevo bloque tendrá su propia bitácora y rama `bloque-2` hasta `bloque-6`. No son ramas feature de GitFlow: son checkpoints de estudio acordados para esta práctica.

Si el ZIP de entrega requiere excluir las bitácoras de estudio, podrán mantenerse en GitHub sin incluirse en ese empaquetado.

## 12. Cierre del bloque

El proyecto base está preparado para continuar con Shared. En el bloque 2 se crearán los bounded contexts y los componentes comunes, se incorporará el DbContext y se adaptará Program.cs. La inicialización real de la base de datos y las reglas del negocio siguen pendientes.
