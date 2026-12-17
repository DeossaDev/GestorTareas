namespace GestorTareas.Domain.DTOs;
// 2. Creamos los DTOs
//Esto son paquetes de Datos JSON que viajan del servidor a la WEB
//Es equivalente a cuando en Django haciamos un Context para mandar datos de plantilla en plantilla
public record TareaDto(
    int Id,
    string Titulo,
    string Descripcion,
    DateTime? FechaLimite,
    bool Completada
    );  

public record CrearTareaRequest(
    string Titulo,
    string? Descripcion,
    DateTime? FechaLimite
    );

public record ActualizarTareaRequest(
    string Titulo,
    string? Descripcion,
    DateTime? FechaLimite,
    bool Completada
    );



// Solo lleva el nuevo estado: marcar/desmarcar una tarea como lista
public record CambiarEstadoRequest(
    bool Completada
    );

//No se necesita DTO para eliminar, con el ID ya es suficiente 