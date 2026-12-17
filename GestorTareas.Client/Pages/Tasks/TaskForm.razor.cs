using GestorTareas.Domain.DTOs;
using GestorTareas.Client.Services;
using Microsoft.AspNetCore.Components;

namespace GestorTareas.Client.Pages.Tasks;

//Aca va toda la logica del formulario
public partial class TaskForm
{
    // Inject es para traer objetos ya armados
    [Inject]
    private TareaApiService TareaService { get; set; } = default!;

    [Inject]
    //Este es el Redirect de Django, funciona de la misma manera, se declara arriba y luego se puede usar normal
    private NavigationManager Navigation { get; set; } = default!;

    [Parameter]
    public int? Id { get; set; }
    //Verificar si aca pasamos el Id que estamos verificando arriba
    private bool EsEdicion => Id.HasValue;

    // Propiedades conectadas con @bind a los inputs del .razor
    private string Titulo { get; set; } = string.Empty;
    private string? Descripcion { get; set; }
    private DateTime? FechaLimite { get; set; }
    private bool Completada { get; set; }

    protected override async Task OnInitializedAsync()
    {
        if (EsEdicion)
        {
            //Aca estamos buscando por un Id para editarlo
            var TareaActual = await TareaService.ObtenerPorIdAsync(Id!.Value);
            //Si la tarea no es null ...
            if (TareaActual != null)
            {
                Titulo = TareaActual.Titulo;
                Descripcion = TareaActual.Descripcion;
                FechaLimite = TareaActual.FechaLimite;
                Completada = TareaActual.Completada;

            }
        }
    }

    // Método conectado al OnClick del AppButton
    private async Task GuardarTarea()
    {
        if (string.IsNullOrWhiteSpace(Titulo)) // o Nombre, según lo tengas
            return;

        bool exito;

        if (EsEdicion)
        {
            var tareaEditada = new ActualizarTareaRequest(Titulo, Descripcion, FechaLimite, Completada);
            exito = await TareaService.ActualizarAsync(Id!.Value, tareaEditada);
        }
        else
        {
            var nuevaTarea = new CrearTareaRequest(Titulo, Descripcion, FechaLimite);
            exito = await TareaService.CrearAsync(nuevaTarea);
        }

        if (exito)
        {
            Navigation.NavigateTo("tareas");
        }
    }
}
