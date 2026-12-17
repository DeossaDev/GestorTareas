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
  tests/GestorTareas.Tests/     xUnit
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

Esqueleto compilando. Sin logica de negocio ni pantallas. La logica la escribe el usuario a mano; Claude guia con instrucciones y revisa.

`docs/diseno-gestor-tareas.md` y `docs/superpowers/plans/` describen la version anterior (MVC + EF Core) y estan desactualizados respecto a esta arquitectura.

## UX de eliminación

La eliminación se confirma con una alerta/diálogo sobre el listado de tareas. No crear una ruta ni una vista completa separada para confirmar el borrado; solo ejecutar la eliminación tras confirmar.

## Comandos

- Compilar: `dotnet build`
- Ejecutar: `dotnet run --project GestorTareas.Web`
- Tests: `dotnet test`
