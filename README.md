# GestorTareas — Contexto de Arquitectura y Guía de Colaboración
 
## 1. Descripción General
Aplicación web de gestión de tareas construida en **C# / .NET** bajo un enfoque de aprendizaje práctico y manual, siguiendo una arquitectura limpia por capas y el patrón **BFF (Backend-for-Frontend)** con **Blazor WebAssembly**.
 
* **Colaboradores:** Bryan Penagos y Yorman.
* **Flujo funcional objetivo (CRUD completo):**
  Todo vive en **una sola pantalla (`/`)**: el listado de tareas a la izquierda y un formulario lateral a la derecha.
  1. **Listado de Tareas:** tarjetas con título, descripción, fecha límite, checkbox *Marcar como lista* y botones de acción. *(Pendiente: filtro por título y por estado — la API ya lo soporta.)*
  2. **Crear Tarea:** el formulario lateral está en modo crear por defecto: Título (`*`), Descripción y Fecha Límite.
  3. **Editar Tarea:** el botón *Actualizar Tarea* de una tarjeta pasa el formulario lateral a modo edición, precargado con sus datos. Se guarda o se cancela sin salir de la pantalla.
  4. **Marcar como lista:** checkbox en cada tarjeta (`PATCH /api/tareas/{id}/estado`); la tarea completada se muestra tachada con un badge *Lista*.
  5. **Eliminar Tarea:** alerta de confirmación (modal/diálogo) sobre el listado; no navega a una página ni crea una vista independiente. Solo se borra definitivamente al confirmar.
 
---
 
## 2. Stack Tecnológico y Reglas de Arquitectura
 
* **Backend / Host (`GestorTareas.Web`):** ASP.NET Core Minimal APIs. Expone exclusivamente endpoints REST bajo `/api/...` y sirve los archivos estáticos del cliente Blazor (`MapFallbackToFile("index.html")`).
* **Frontend (`GestorTareas.Client`):** Blazor WebAssembly (SPA) + Bootstrap 5.
* **Acceso a Datos (`GestorTareas.Infrastructure`):** **Dapper** (micro-ORM con SQL directo; **no** se usa Entity Framework Core).
* **Núcleo y Contratos (`GestorTareas.Domain` y `GestorTareas.Application`):** Entidades puras, interfaces de repositorio y DTOs (`record`).
 
### Reglas estrictas de código
1. **Separación de responsabilidades:**
   * `GestorTareas.Web` **solo** maneja endpoints `/api/...` y configuración del servidor (nunca vistas HTML).
   * `GestorTareas.Client` **solo** maneja pantallas (`@page`), componentes visuales y llamadas HTTP hacia `/api/...`.
2. **Code-Behind en Blazor:** Evitar bloques `@code { ... }` extensos dentro de los `.razor`. Mantener el `.razor` limpio para HTML/UI y separar la lógica en archivos parciales `NombreComponente.razor.cs` cuando crezca.
3. **Dependencias entre proyectos:**
   * `Domain` $\rightarrow$ sin dependencias.
   * `Application` $\rightarrow$ referencia solo a `Domain`.
   * `Infrastructure` $\rightarrow$ referencia solo a `Application`.
   * `Client` $\rightarrow$ referencia solo a `Domain`.
   * `Web` $\rightarrow$ referencia a `Application`, `Infrastructure` y `Client`.
 
---
 
## 3. Estructura Actual del Repositorio
 
```text
GestorTareas/
├─ GestorTareas.Domain/
│   ├─ Entities/
│   │   └─ Tarea.cs              # Entidad base (Id, Titulo, Descripcion, FechaLimite, Completada)
│   └─ DTOs/
│       └─ TareaDtos.cs          # CrearTareaRequest, ActualizarTareaRequest, CambiarEstadoRequest, TareaDto
├─ GestorTareas.Application/
│   └─ Interfaces/
│       └─ ITareaRepository.cs   # Contrato del repositorio
├─ GestorTareas.Infrastructure/
│   └─ Repositories/
│       └─ TareaRepository.cs    # Repositorio Dapper + SQLite (crea la tabla Tareas si no existe)
├─ GestorTareas.Web/
│   └─ Program.cs                # Host BFF: sirve Blazor WASM y expone los endpoints /api/tareas
├─ GestorTareas.Tests/           # xUnit (tests del repositorio)
└─ GestorTareas.Client/
    ├─ Layout/
    │   └─ MainLayout.razor      # Plantilla maestra con barra superior y @Body
    ├─ Pages/
    │   ├─ Tasks/
    │   │   ├─ TaskList.razor    # Pantalla unica (@page "/"): listado + formulario lateral
    │   │   └─ TaskForm.razor    # Formulario lateral (componente): modo crear / editar
    │   └─ NotFound.razor
    ├─ Components/
    │   └─ AppButton.razor       # Boton reutilizable
    ├─ Services/
    │   └─ TareaApiService.cs    # Llamadas HTTP hacia /api/tareas
    ├─ App.razor                 # Enrutador configurado con DefaultLayout = MainLayout
    └─ Program.cs
