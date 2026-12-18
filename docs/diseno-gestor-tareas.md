# Gestor de Tareas: CRUD en .NET con Clean Architecture (para quien viene de Django)

> **Documento histórico, desactualizado:** describe una versión anterior con MVC + Razor + EF Core. La arquitectura vigente está en `AGENTS.md` y `README.md`. En la UX vigente, eliminar se confirma mediante una alerta sobre el listado; no existe una vista/ruta separada de eliminación.

## Intención
Aprender el backend de .NET relacionando cada pieza con su equivalente en Django. Un CRUD pequeño, con lo básico, hecho a mano para entender qué pasa en cada capa.

## Metas
- CRUD completo de **Tareas** con vistas HTML (plantillas Razor).
- Listado con **filtros** (estado y búsqueda por texto) vía query string.
- Pasar datos entre vistas: parámetros de ruta, formularios POST y mensajes `TempData`.
- Clean Architecture real, con dependencias apuntando hacia adentro.

## No-metas / anti-metas
- Sin MediatR, CQRS, AutoMapper, Repository genérico ni Identity (login).
- Sin front-end JS ni API REST.
- Anti-meta: código que funciona pero que el usuario no puede explicar.

## Enfoque elegido
**ASP.NET Core MVC + Razor** (alternativas descartadas: Razor Pages, por menos separación vista/lógica; Web API + SPA, por añadir un segundo mundo). Decisión delegada al usuario y tomada por mí.

## Stack (mis decisiones)
- .NET 10 (LTS, ya instalado: SDK 10.0.401).
- EF Core + SQLite (equivalente a `db.sqlite3`), con migraciones.
- xUnit para pruebas unitarias.

## Estructura
```
GestorTareas/
  src/
    GestorTareas.Domain/          # entidad Tarea + reglas (sin dependencias)
    GestorTareas.Application/     # casos de uso, interfaces, DTOs
    GestorTareas.Infrastructure/  # EF Core, DbContext, repositorio, migraciones
    GestorTareas.Web/             # controllers, ViewModels, vistas Razor, Program.cs
  tests/
    GestorTareas.Tests/
```
Dependencias: Web -> Application, Infrastructure; Infrastructure -> Application; Application -> Domain; Domain -> nada.

## Equivalencias con Django
| Django | Aquí |
|---|---|
| `models.py` | `Domain/Tarea.cs` (entidad con reglas) |
| QuerySet / ORM | `ITareaRepository` (Application) implementado con EF Core (Infrastructure) |
| views.py | `TareasController` |
| `context` del template | ViewModel |
| templates + `{% for %}` | vistas `.cshtml` con `@foreach` |
| `request.GET` | parámetros del action (model binding) |
| `forms.py` / validación | DataAnnotations en el ViewModel + `ModelState` |
| `messages` framework | `TempData` |
| `redirect()` | `RedirectToAction()` (patrón Post/Redirect/Get) |
| `urls.py` | enrutamiento por convención `{controller}/{action}/{id?}` |
| `settings.py` | `appsettings.json` + `Program.cs` (inyección de dependencias) |
| `migrate` | `dotnet ef database update` |

## Dominio
`Tarea`: Id, Titulo (obligatorio, máx. 100), Descripcion (opcional), Estado (`Pendiente`/`Completada`), FechaCreacion.
Reglas: no se crea sin título; no se puede completar una tarea ya completada. Las reglas viven en la entidad, no en el controller.

## Casos de uso (Application)
Listar(filtro estado, texto), ObtenerPorId, Crear, Actualizar, Completar, Eliminar. Una clase `TareaService` que usa `ITareaRepository`.

## Pantallas
- `/Tareas`: tabla con filtros (estado, búsqueda) y botones por fila.
- `/Tareas/Crear`, `/Tareas/Editar/5`: formulario con validación.
- Eliminar desde el listado: alerta de confirmación en contexto (modal/diálogo); confirmar ejecuta el borrado y cancelar cierra la alerta. No se navega a `/Tareas/Eliminar/5` ni se crea una vista completa separada.
- Mensaje de éxito tras cada operación (TempData).

## Orden de construcción (cada paso explicado con su equivalente en Django)
1. Solución y proyectos + referencias.
2. Domain: entidad + tests de reglas.
3. Application: interfaz + servicio + tests.
4. Infrastructure: DbContext, repositorio, migración.
5. Web: Program.cs (DI), listado con filtros.
6. Crear, editar, completar, eliminar con TempData.
7. Repaso: recorrer una petición de punta a punta.

## A criterio del constructor
Estilos mínimos (Bootstrap por defecto de la plantilla), nombres en español para el dominio.
