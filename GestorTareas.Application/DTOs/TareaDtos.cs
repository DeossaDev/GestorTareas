namespace GestorTareas.Application.DTOs;
// 2. Creamos los DTOs
//Esto son paquetes de Datos JSON que viajan del servidor a la WEB
//Es equivalente a cuando en Django haciamos un Context para mandar datos de plantilla en plantilla
public record TareaDto(
    int Id,
    string Nombre,
    string Descripcion,
    DateTime FechaLimite,
    bool Completado
    );  

public record CrearTareaRequest(
    string Nombre,
    string? Descripcion,
    DateTime FechaLimite
    );

public record ActualizarTareaRequest(
    string Nombre,
    string? Descripcion,
    DateTime FechaLimite,
    bool Completado
    );



//No se necesita DTO para eliminar, con el ID ya es suficiente 