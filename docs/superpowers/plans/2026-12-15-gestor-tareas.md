# Gestor de Tareas Implementation Plan

> **Plan histórico, no aplicable a la arquitectura vigente:** fue escrito para MVC + EF Core y queda supersedido por `AGENTS.md` / `README.md`. Su paso MVC de confirmación en una vista `Eliminar.cshtml` no describe la UX actual: eliminar se confirma con una alerta desde el listado, sin página separada.

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** CRUD de Tareas en ASP.NET Core MVC con Clean Architecture, explicado paso a paso contra Django.

**Architecture:** Cuatro proyectos (Domain, Application, Infrastructure, Web) + tests. Las dependencias apuntan hacia adentro: Web -> Application, Infrastructure; Infrastructure -> Application; Application -> Domain; Domain -> nada. Las reglas de negocio viven en la entidad; el acceso a datos se abstrae con `ITareaRepository`.

**Tech Stack:** .NET 10 (SDK 10.0.401), ASP.NET Core MVC + Razor, EF Core + SQLite, xUnit.

**Spec:** `docs/diseno-gestor-tareas.md`

## Global Constraints

- .NET 10, `net10.0` en todos los proyectos.
- Raíz de la solución: `GestorTareas/` con `src/` y `tests/`; nombres de proyecto `GestorTareas.Domain|Application|Infrastructure|Web|Tests`.
- Sin MediatR, CQRS, AutoMapper, repositorio genérico, Identity, JS de front-end ni API REST.
- Sin DTOs en Application (decisión del plan: el servicio devuelve entidades; los ViewModels viven en Web). Cambia respecto al borrador del spec, que mencionaba DTOs.
- Nombres de dominio en español. Título obligatorio, máx. 100 caracteres.
- Tras cada paso de construcción, explicar al usuario el equivalente en Django (tabla del spec).
- Estado: `Pendiente` | `Completada`.

## Review Focus

- Título solo con espacios en blanco: se rechaza (Domain y formulario).
- Título de 101 caracteres: se rechaza; de 100: se acepta.
- Búsqueda con `%` o `_` en el texto: se trata como literal, no como comodín.
- `?estado=xyz` inválido en el listado: se ignora y se muestran todas, sin error 500.
- Id inexistente en Editar/Eliminar/Completar: responde 404.
- Completar una tarea ya completada (doble clic, back del navegador): mensaje de error, sin excepción sin manejar.

---

### Task 1: Solución y proyectos

**Files:**
- Create: `GestorTareas/GestorTareas.slnx`, los cinco proyectos, `GestorTareas/.gitignore`, `GestorTareas/.config/dotnet-tools.json`

**Interfaces:**
- Produces: referencias entre proyectos según Architecture; tool local `dotnet-ef`.

- [ ] **Step 1: Crear solución y proyectos** con `dotnet new sln`, `classlib` (Domain, Application, Infrastructure), `mvc` (Web), `xunit` (Tests), todos en `net10.0`, dentro de `src/` y `tests/`.
- [ ] **Step 2: Añadir referencias** con `dotnet add reference` según Architecture; Tests referencia Domain, Application e Infrastructure.
- [ ] **Step 3: Paquetes.** Infrastructure: `Microsoft.EntityFrameworkCore.Sqlite`. Web: `Microsoft.EntityFrameworkCore.Design`. Tests: `Microsoft.EntityFrameworkCore.Sqlite`. Todos versión 10.x. Crear manifiesto de tools local e instalar `dotnet-ef`.
- [ ] **Step 4: `.gitignore`** con `dotnet new gitignore`, y `git init`.
- [ ] **Step 5: Verificar.** Run: `dotnet build` desde `GestorTareas/`. Expected: `Build succeeded`, 0 errores.
- [ ] **Step 6: Commit** `"scaffold solución y proyectos"`.

### Task 2: Domain, entidad Tarea

**Files:**
- Create: `src/GestorTareas.Domain/EstadoTarea.cs`, `Tarea.cs`, `DominioException.cs`
- Test: `tests/GestorTareas.Tests/Domain/TareaTests.cs`

**Interfaces:**
- Produces:
  - `enum EstadoTarea { Pendiente, Completada }`
  - `class DominioException : Exception` (ctor `string mensaje`)
  - `class Tarea` con `int Id`, `string Titulo`, `string? Descripcion`, `EstadoTarea Estado`, `DateTime FechaCreacion` (setters privados; ctor privado sin parámetros para EF)
  - `static Tarea Crear(string titulo, string? descripcion, DateTime ahora)`
  - `void Actualizar(string titulo, string? descripcion)`
  - `void Completar()`

- [ ] **Step 1: Escribir tests que fallan** en `TareaTests`:
  - `Crear_ConDatosValidos_QuedaPendienteConFecha` (Estado == Pendiente, FechaCreacion == ahora, Titulo recortado con Trim)
  - `Crear_ConTituloVacioOEspacios_Lanza` (Theory: `""`, `"   "`) -> `DominioException`
  - `Crear_ConTitulo101Caracteres_Lanza` y `Crear_ConTitulo100Caracteres_Funciona`
  - `Completar_UnaVez_CambiaEstado` y `Completar_DosVeces_Lanza`
  - `Actualizar_ConTituloInvalido_Lanza_YNoCambiaNada`
- [ ] **Step 2: Ejecutar.** Run: `dotnet test --filter TareaTests`. Expected: FAIL (no compila).
- [ ] **Step 3: Implementar** las firmas de Interfaces; la validación del título es un método privado compartido por `Crear` y `Actualizar`.
- [ ] **Step 4: Ejecutar.** Expected: PASS.
- [ ] **Step 5: Commit** `"domain: entidad Tarea con reglas"`.

### Task 3: Application, interfaz y servicio

**Files:**
- Create: `src/GestorTareas.Application/ITareaRepository.cs`, `TareaService.cs`
- Test: `tests/GestorTareas.Tests/Application/TareaServiceTests.cs`, `tests/GestorTareas.Tests/Application/FakeTareaRepository.cs`

**Interfaces:**
- Consumes: `Tarea`, `EstadoTarea`, `DominioException` (Task 2).
- Produces:
  - `interface ITareaRepository`: `Task<List<Tarea>> ListarAsync(EstadoTarea? estado, string? texto)`, `Task<Tarea?> ObtenerPorIdAsync(int id)`, `Task AgregarAsync(Tarea t)`, `Task ActualizarAsync(Tarea t)`, `Task EliminarAsync(Tarea t)`
  - `class TareaService(ITareaRepository repo, TimeProvider reloj)` con `Task<List<Tarea>> ListarAsync(EstadoTarea? estado, string? texto)`, `Task<Tarea?> ObtenerPorIdAsync(int id)`, `Task<Tarea> CrearAsync(string titulo, string? descripcion)`, `Task<bool> ActualizarAsync(int id, string titulo, string? descripcion)`, `Task<bool> CompletarAsync(int id)`, `Task<bool> EliminarAsync(int id)`. Los `bool` son `false` cuando el id no existe; las violaciones de reglas propagan `DominioException`.

- [ ] **Step 1: Escribir `FakeTareaRepository`** (lista en memoria; `ListarAsync` filtra por estado y por texto contiene, sin distinguir mayúsculas) y tests que fallan:
  - `Crear_GuardaTareaPendienteConFechaDelReloj` (usa `FakeTimeProvider` o un `TimeProvider` propio)
  - `Listar_FiltraPorEstado`
  - `Completar_IdInexistente_DevuelveFalse` y `Completar_IdExistente_CambiaEstado_YDevuelveTrue`
  - `Completar_YaCompletada_PropagaDominioException`
  - `Actualizar_IdInexistente_DevuelveFalse`, `Eliminar_IdExistente_LaQuitaYDevuelveTrue`
- [ ] **Step 2: Ejecutar.** Expected: FAIL (no compila).
- [ ] **Step 3: Implementar** interfaz y servicio. El servicio solo orquesta: busca, delega la regla a la entidad, persiste.
- [ ] **Step 4: Ejecutar.** Run: `dotnet test`. Expected: PASS.
- [ ] **Step 5: Commit** `"application: ITareaRepository y TareaService"`.

### Task 4: Infrastructure, EF Core, SQLite y migración

**Files:**
- Create: `src/GestorTareas.Infrastructure/AppDbContext.cs`, `TareaRepository.cs`, `DependencyInjection.cs`, carpeta `Migrations/`
- Test: `tests/GestorTareas.Tests/Infrastructure/TareaRepositoryTests.cs`

**Interfaces:**
- Consumes: `ITareaRepository`, `Tarea` (Tasks 2-3).
- Produces: `AppDbContext(DbContextOptions<AppDbContext>)` con `DbSet<Tarea> Tareas`; `TareaRepository(AppDbContext)` : `ITareaRepository`; `static IServiceCollection AddInfrastructure(this IServiceCollection s, string connectionString)` que registra el DbContext (SQLite) y `ITareaRepository`.

- [ ] **Step 1: Tests que fallan** contra SQLite en memoria (conexión abierta `DataSource=:memory:`, `EnsureCreated`):
  - `Agregar_YObtenerPorId_RecuperaLaTarea`
  - `Listar_FiltraPorTextoEnTituloODescripcion_SinImportarMayusculas`
  - `Listar_ConPorcentajeEnTexto_LoTrataComoLiteral` (tareas "100% listo" y "otra"; buscar `%` devuelve solo la primera) y lo mismo con `_`
  - `Listar_OrdenaPorFechaCreacionDescendente`
  - `Eliminar_QuitaLaTarea`
- [ ] **Step 2: Ejecutar.** Expected: FAIL.
- [ ] **Step 3: Implementar.** Configurar en `OnModelCreating`: `Titulo` requerido con `HasMaxLength(100)`, `Estado` guardado como string (`HasConversion<string>()`). El filtro de texto usa `EF.Functions.Like` con `ESCAPE '\'`, escapando `\`, `%` y `_` en el texto.
- [ ] **Step 4: Ejecutar.** Expected: PASS.
- [ ] **Step 5: Migración.** Run: `dotnet ef migrations add Inicial --project src/GestorTareas.Infrastructure --startup-project src/GestorTareas.Web`. Expected: archivos en `Migrations/` (requiere que Web ya llame a `AddInfrastructure`, ver Task 5 Step 1; si falla por eso, hacer Task 5 Step 1 primero).
- [ ] **Step 6: Commit** `"infrastructure: DbContext, repositorio y migración inicial"`.

### Task 5: Web, DI y listado con filtros

**Files:**
- Modify: `src/GestorTareas.Web/Program.cs`, `appsettings.json`, `Views/Shared/_Layout.cshtml` (enlace "Tareas" en el menú)
- Create: `Controllers/TareasController.cs`, `Models/TareaListaViewModel.cs`, `Views/Tareas/Index.cshtml`
- Modify: `Controllers/HomeController.cs` o ruta por defecto para que `/` redirija a `/Tareas`
- Test: `tests/GestorTareas.Tests/Web/TareasControllerTests.cs`

**Interfaces:**
- Consumes: `TareaService`, `AddInfrastructure` (Tasks 3-4).
- Produces: `TareasController(TareaService)` con `Task<IActionResult> Index(string? estado, string? q)`; `TareaListaViewModel { List<Tarea> Tareas; string? Estado; string? Q }`.

- [ ] **Step 1: Cableado.** Connection string `Default` = `Data Source=tareas.db` en `appsettings.json`; en `Program.cs`: `AddInfrastructure(...)`, `AddScoped<TareaService>()`, `AddSingleton(TimeProvider.System)`; aplicar migraciones al arrancar solo en Development (`db.Database.Migrate()`).
- [ ] **Step 2: Tests que fallan** (controller con `FakeTareaRepository` reutilizado):
  - `Index_SinFiltros_DevuelveTodas`
  - `Index_ConEstadoCompletada_SoloLasCompletadas`
  - `Index_ConEstadoInvalido_IgnoraElFiltro_YNoFalla`
  - `Index_ConQ_FiltraPorTexto_YConservaQEnElViewModel`
- [ ] **Step 3: Implementar** `Index` (parsear `estado` con `Enum.TryParse` ignorando mayúsculas y, si falla, `null`) y la vista: formulario GET con select de estado y caja de búsqueda, tabla con título, estado, fecha y mensaje "No hay tareas" cuando está vacía.
- [ ] **Step 4: Ejecutar tests.** Expected: PASS.
- [ ] **Step 5: Ejecutar la app.** Run: `dotnet run --project src/GestorTareas.Web`. Expected: `/Tareas` carga la tabla vacía y se crea `tareas.db`.
- [ ] **Step 6: Commit** `"web: cableado de DI y listado con filtros"`.

### Task 6: Crear y editar

**Files:**
- Create: `Models/TareaFormViewModel.cs`, `Views/Tareas/Crear.cshtml`, `Views/Tareas/Editar.cshtml`, `Views/Tareas/_Form.cshtml`
- Modify: `Controllers/TareasController.cs`
- Test: `tests/GestorTareas.Tests/Web/TareasControllerTests.cs`

**Interfaces:**
- Produces: `TareaFormViewModel { int Id; [Required][StringLength(100)] string Titulo; string? Descripcion }`; acciones `Crear()` GET, `Crear(TareaFormViewModel)` POST, `Editar(int id)` GET, `Editar(TareaFormViewModel)` POST. POST con `[ValidateAntiForgeryToken]`.

- [ ] **Step 1: Tests que fallan:**
  - `CrearPost_Valido_GuardaYRedirigeAIndex_ConTempDataExito`
  - `CrearPost_TituloVacio_VuelveALaVistaConErrorEnModelState`
  - `CrearPost_TituloSoloEspacios_VuelveALaVistaConError` (captura `DominioException` y la añade a `ModelState`)
  - `EditarGet_IdInexistente_Devuelve404`
  - `EditarPost_Valido_ActualizaYRedirige`
- [ ] **Step 2: Ejecutar.** Expected: FAIL.
- [ ] **Step 3: Implementar** acciones y vistas con Tag Helpers (`asp-for`, `asp-validation-for`); patrón Post/Redirect/Get con `TempData["Exito"]`; mostrar `TempData["Exito"]` en `_Layout.cshtml`.
- [ ] **Step 4: Ejecutar tests.** Expected: PASS.
- [ ] **Step 5: Probar a mano** crear y editar en el navegador.
- [ ] **Step 6: Commit** `"web: crear y editar tareas"`.

### Task 7: Completar y eliminar

**Files:**
- Create: `Views/Tareas/Eliminar.cshtml`
- Modify: `Controllers/TareasController.cs`, `Views/Tareas/Index.cshtml` (botones), `_Layout.cshtml` (mostrar `TempData["Error"]`)
- Test: `tests/GestorTareas.Tests/Web/TareasControllerTests.cs`

**Interfaces:**
- Produces: `Completar(int id)` POST, `Eliminar(int id)` GET (confirmación), `EliminarConfirmado(int id)` POST (`[ActionName("Eliminar")]`).

- [ ] **Step 1: Tests que fallan:**
  - `CompletarPost_Existente_CompletaYRedirige`
  - `CompletarPost_YaCompletada_RedirigeConTempDataError_SinExcepcion`
  - `CompletarPost_IdInexistente_Devuelve404`
  - `EliminarGet_IdInexistente_Devuelve404`
  - `EliminarPost_Existente_LaQuitaYRedirige`
- [ ] **Step 2: Ejecutar.** Expected: FAIL.
- [ ] **Step 3: Implementar.** Completar y eliminar desde el listado usan formularios POST con antiforgery; el botón "Completar" no aparece en tareas ya completadas.
- [ ] **Step 4: Ejecutar `dotnet test`.** Expected: todos PASS.
- [ ] **Step 5: Recorrido manual completo** (crear, filtrar, completar, doble completar con pestaña vieja, editar, eliminar).
- [ ] **Step 6: Commit** `"web: completar y eliminar tareas"`.

### Task 8: Repaso de punta a punta

**Files:**
- Create: `docs/recorrido-de-una-peticion.md`

- [ ] **Step 1: Escribir el recorrido** de `GET /Tareas?estado=Pendiente&q=compra` por cada capa (ruta -> controller -> service -> repositorio -> SQL -> entidad -> ViewModel -> Razor), con el equivalente Django de cada salto, en menos de una página.
- [ ] **Step 2: Verificar** que cada archivo y método citado existe (`Grep`).
- [ ] **Step 3: Commit** `"docs: recorrido de una petición"`.
