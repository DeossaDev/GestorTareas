namespace Gestor.Tareas.Domain.Entities;

// 1. Lo primero es crear una Entidad. Similar a DJANGO solo que aca solo creamos sus propiedades

public class Tarea
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string? Descripcion {  get; set; } = string.Empty;

    // El ? significa que nulleable (opcional) Se puede dejar vacio
    public DateTime? FechaLimite { get; set; }
    public bool Completada { get; set; }
}   