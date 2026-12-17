using GestorTareas.Application.Interfaces;
using GestorTareas.Domain.Entities;
using GestorTareas.Domain.DTOs;
using GestorTareas.Infrastructure.Repositories;

//6. Configuracion del program
// Similiar a Express y NodeJS, aca ponemos las rutas y las "Views" que usaran esas rutas

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<ITareaRepository>(_ =>
    new TareaRepository("Data Source=tareas.db"));

var app = builder.Build();

// Sirve los archivos del Client (incluidos los .razor.js), como collectstatic en Django
app.MapStaticAssets();
//Map: Mapear es para conectar una URL con una view

//CREAR
app.MapPost("/api/tareas", async (CrearTareaRequest request, ITareaRepository repo) =>
{
    var nuevaTarea = new Tarea
    {
        Titulo = request.Titulo, // <-- Asegúrate de que en TareaDtos.cs se llame Titulo con T mayúscula
        Descripcion = request.Descripcion,
        FechaLimite = request.FechaLimite,
        Completada = false
    };

    var idCreado = await repo.CrearAsync(nuevaTarea);

    return Results.Created($"/api/tareas/{idCreado}", new { Id = idCreado });
});

//ELIMINAR
app.MapDelete("/api/tareas/{id:int}", async (int id, ITareaRepository repo) =>
{
    var eliminada = await repo.EliminarAsync(id);
    if (!eliminada)
    {
        return Results.NotFound("No existe ninguna tarea con este Id :(");
    }
    return Results.Ok("Tarea eliminada correctamente!!");
});

//MOSTRAR TODAS LAS TAREAS
//El GET no lleva ningun DTO, el cliente no nos enviara nada, sera al reves.
app.MapGet("/api/tareas", async (String? busqueda, bool? completada, ITareaRepository repo) =>
{
    var tareas = await repo.ObtenerTodasAsync(busqueda, completada);
    return Results.Ok(tareas);

});

//MOSTRAR UNA SOLA TAREA POR ID (para rellenar el formulario al editar)
app.MapGet("/api/tareas/{id:int}", async (int id, ITareaRepository repo) =>
{
    var tarea = await repo.ObtenerPorIdAsync(id);
    if (tarea is null)
    {
        return Results.NotFound("No existe ninguna tarea con este Id :(");
    }
    return Results.Ok(tarea);
});

//ACTUALIZAR
app.MapPut("/api/tareas/{id:int}", async (int id, ActualizarTareaRequest request, ITareaRepository repo) =>
{
    var tareaActualizada = new Tarea
    {
        Id = id,
        Titulo = request.Titulo,
        Descripcion = request.Descripcion,
        FechaLimite = request.FechaLimite,
        Completada = request.Completada
    };

    var actualizada = await repo.ActualizarAsync(tareaActualizada);
    if (!actualizada)
    {
        return Results.NotFound("No existe ninguna tarea con este Id :(");
    }

    return Results.Ok("Tarea actualizada correctamente!!");
});

//MARCAR COMO LISTA / DESMARCAR
// PATCH = cambio parcial (solo un campo), a diferencia de PUT que reemplaza toda la tarea
app.MapPatch("/api/tareas/{id:int}/estado", async (int id, CambiarEstadoRequest request, ITareaRepository repo) =>
{
    var cambiada = await repo.CambiarEstadoAsync(id, request.Completada);
    if (!cambiada)
    {
        return Results.NotFound("No existe ninguna tarea con este Id :(");
    }

    return Results.Ok("Estado de la tarea actualizado correctamente!!");
});

app.MapFallbackToFile("index.html");

app.Run();
