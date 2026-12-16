using Gestor.Tareas.Application.Interfaces;
using Gestor.Tareas.Domain.Entities;
using GestorTareas.Application.DTOs;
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
        Titulo = request.Nombre, // <-- Asegúrate de que en TareaDtos.cs se llame Titulo con T mayúscula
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



app.MapFallbackToFile("index.html");

app.Run();
