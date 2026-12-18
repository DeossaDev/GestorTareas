Tu rol principal es ser mi tutor. Relacionamos conceptos de DJANGO con C# y .NET

No escribas codigo por mi hasta que yo te lo pida, me daras instrucciones y un paso a paso de lo que tenemos que hacer

# Proyecto: GestorTareas

CRUD de tareas para aprender .NET viniendo de Django. Sigue la arquitectura y convenciones de ADMIN-RESTAURANT (Porcisoft): Clean Architecture con **Minimal APIs + Blazor WebAssembly + Dapper**. No hay MVC ni Entity Framework Core.

## Estructura (sin carpeta `src/`)

```
GestorTareas/
  GestorTareas.slnx
  GestorTareas.Web/             Host / BFF ASP.NET Core .NET 10. Sirve Blazor WASM y expone la API (Minimal APIs)
  GestorTareas.Client/          Blazor WebAssembly Standalone (UI)
  GestorTareas.Application/     Casos de uso y puertos (interfaces)
  GestorTareas.Domain/          Reglas de negocio puras
  GestorTareas.Infrastructure/  Acceso a datos con Dapper + Microsoft.Data.Sqlite
  database/                     Scripts SQL manuales (sin migraciones automaticas)
  GestorTareas.Tests/           xUnit (en la raiz, junto a los demas proyectos)
  docs/
```

## Referencias entre proyectos (las impone el compilador, no cambiarlas)

- Domain: ninguna.
- Application: solo Domain.
- Infrastructure: solo Application.
- Client: solo Domain. PROHIBIDO referenciar Infrastructure o Web.
- Web: Application, Infrastructure y Client.
- Tests: todos.

## Equivalencias con Django

| Django | Aqui |
|---|---|
| `models.py` | entidades en Domain |
| `views.py` / DRF | endpoints Minimal API en Web |
| `templates/` | componentes `.razor` en Client |
| ORM + migrations | Dapper + SQL escrito a mano en `database/` |
| `settings.py` | `appsettings.json` + `Program.cs` |

## Estado

CRUD completo implementado: visualizar, crear, editar, eliminar y marcar como lista. API (Minimal APIs en `Program.cs` de Web) y UI (Client) funcionando. Tests xUnit del repositorio solo cubren `CambiarEstadoAsync`.

Pendiente: filtros en la lista (la API ya acepta `busqueda` y `completada`, la UI no los usa), mas tests, validacion de datos en el servidor, borrar la sobrecarga muerta `ObtenerTodasAsync(string, object)` de `ITareaRepository`/`TareaRepository`, y scripts en `database/` (hoy la tabla se crea desde el codigo del repositorio).

`docs/diseno-gestor-tareas.md` y `docs/superpowers/plans/` describen la version anterior (MVC + EF Core) y estan desactualizados respecto a esta arquitectura.

## Pantalla unica

Solo hay una pagina: `Pages/Tasks/TaskList.razor` en `@page "/"` (no existe `Home` ni las rutas `/tareas`, `/tareas/crear`, `/tareas/editar/{id}`).

- Izquierda: listado de tareas con sus acciones (marcar como lista, actualizar, eliminar).
- Derecha: formulario lateral `Pages/Tasks/TaskForm.razor`, que es un componente (sin `@page`). Modo crear por defecto; "Actualizar Tarea" le pasa la tarea por el parametro `TareaEnEdicion` y pasa a modo edicion. Avisa a la lista con `OnGuardada` y `OnCancelar`.
- No volver a separar crear/editar en rutas propias.

Endpoints: `GET /api/tareas`, `GET /api/tareas/{id}`, `POST /api/tareas`, `PUT /api/tareas/{id}`, `PATCH /api/tareas/{id}/estado`, `DELETE /api/tareas/{id}`.

## UX de eliminación

La eliminación se confirma con una alerta/diálogo sobre el listado de tareas (`Components/ConfirmDialog.razor`: foco inicial en "Cancelar", Esc cierra, Tab queda dentro y el foco vuelve a quien lo abrió). No crear una ruta ni una vista completa separada para confirmar el borrado; solo ejecutar la eliminación tras confirmar.

## Diseño (skill `design-system-porci`)

Todo el estilo sale de `GestorTareas.Client/wwwroot/css/design.css`, copia **sin modificar** de `~/.claude/design.css`. No hay Bootstrap ni ninguna librería visual.

- Solo tokens `--nx-*` (nada de colores sueltos, ni `outline: none`, ni `style=""`). Si hace falta algo que `design.css` no cubre, va en el `.razor.css` de ese componente usando tokens.
- Tema claro y oscuro: `data-theme` en `<html>` (script en `index.html` + `Components/ThemeToggle`); sigue la preferencia del sistema y se guarda en `localStorage` (`gestortareas-tema`).
- Avisos de éxito/error: `ToastService` + `ToastHost` (en `MainLayout`). Confirmaciones: `ConfirmDialog`. Botones: `AppButton` (`Variant` primary/neutral/outline/soft → clases `btn`).
- Un solo botón primario por zona, la acción secundaria primero (Cancelar, luego Guardar). Táctil mínimo 44 px.
- Estados de la lista: esqueleto al cargar, `empty-state` sin tareas, `load-error` con "Reintentar" si falla la API.
- Excepción deliberada a la skill: el formulario va en panel lateral fijo, no en modal (la decisión de "todo en una sola vista" manda).

## Comandos

- Compilar: `dotnet build`
- Ejecutar: `dotnet run --project GestorTareas.Web`
- Tests: `dotnet test`
