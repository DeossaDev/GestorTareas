using Gestor.Tareas.Domain.Entities;
namespace Gestor.Tareas.Application.Interfaces;

// 3. Creamos las interfaces los "Contratos" Toda clase que herede de esta interfaz esta en la obligacion de usar sus metodos

public interface ITareaRepository
{
    //Los <> Son para guardar un tipo de dato, cuando termine el proceso me devuelve ese tipo de datos  
    Task<IEnumerable<Tarea>> ObtenerTodasAsync(string? busqueda = null, bool? completada = null);
    Task<Tarea?>ObtenerPorIdAsync(int id);
    Task<int>CrearAsync(Tarea tarea);
    Task<bool>ActualizarAsync(Tarea tarea);
    Task<bool> CambiarEstadoAsync(int id, bool completada);
    //Usamos el ID para identificarlo en la DB y saber cual se eliminara
    Task<bool>EliminarAsync(int Id);
    Task<object?> ObtenerTodasAsync(string busqueda, object completada);
}