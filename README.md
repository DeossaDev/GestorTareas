# GestorTareas — Contexto de Arquitectura y Guía de Colaboración
 
## 1. Descripción General
Aplicación web de gestión de tareas construida en **C# / .NET** bajo un enfoque de aprendizaje práctico y manual, siguiendo una arquitectura limpia por capas y el patrón **BFF (Backend-for-Frontend)** con **Blazor WebAssembly**.
 
* **Colaboradores:** Bryan Penagos y Yorman.
* **Flujo funcional objetivo (CRUD completo):**
  1. **Listado de Tareas (`/tareas`):** Tabla con filtro por título, filtro por estado (*Todas / Pendientes / Completadas*), checkbox de completado rápido y botones de acción.
  2. **Crear Tarea (`/tareas/crear`):** Formulario con Título (`*`), Descripción y Fecha Límite.
  3. **Editar Tarea (`/tareas/editar/{id:int}`):** Formulario precargado con los datos de la tarea + checkbox *Marcar como completada*.
  4. **Eliminar Tarea:** alerta de confirmación (modal/diálogo) sobre el listado; no navega a una página ni crea una vista independiente. Solo se borra definitivamente al confirmar.
 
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
│   └─ Entities/
│       └─ Tarea.cs              # Entidad base (Id, Titulo, Descripcion, FechaLimite, Completada)
├─ GestorTareas.Application/     # Pendiente: DTOs e interfaces (ITareaRepository)
├─ GestorTareas.Infrastructure/  # Pendiente: Repositorio Dapper y script/inicializador SQL
├─ GestorTareas.Web/
│   └─ Program.cs                # Host BFF configurado para servir Blazor WASM
└─ GestorTareas.Client/
    ├─ Layout/
    │   └─ MainLayout.razor      # Plantilla maestra con barra de navegación y @Body
    ├─ Pages/
    │   └─ Home.razor            # Pantalla inicial (@page "/")
    ├─ Components/               # Componentes visuales reutilizables
    ├─ App.razor                 # Enrutador configurado con DefaultLayout = MainLayout
    └─ Program.cs
