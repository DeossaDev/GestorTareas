using GestorTareas.Client.Services;
using GestorTareas.Domain.Entities;
using Microsoft.AspNetCore.Components;

namespace GestorTareas.Client.Pages.Tasks;

public partial class TaskList
{
    [Inject]
    private TareaApiService TareaService { get; set; } = default!;
    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    private List<Tarea> Tareas { get; set; } = [];
    private bool Cargando { get; set; } = true;

    // Estado del proceso de eliminación
    private Tarea? TareaSeleccionada { get; set; }
    private bool MostrarModalEliminar { get; set; }
    private bool Eliminando { get; set; }
    private String? ErrorEliminacion { get; set; }

    protected override async Task OnInitializedAsync()
    {
        Tareas = await TareaService.ObtenerTodasAsync();
        Cargando = false;
    }

    private void AbrirModalEliminar(Tarea tarea)
    {
        TareaSeleccionada = tarea;
        ErrorEliminacion = null;
        MostrarModalEliminar = true;
    }

    private async Task CancelarEliminacion()
    {
        if (Eliminando)
            return;

        MostrarModalEliminar = false;
        TareaSeleccionada = null;
        ErrorEliminacion = null;
    }

    private async Task ConfirmarEliminacionAsync()
    {
        if (TareaSeleccionada is null || Eliminando)
            return;

        Eliminando = true;
        ErrorEliminacion = null;

        try
        {
            var eliminada = await TareaService.EliminarAsync(TareaSeleccionada.Id);

            if (!eliminada)
            {
                ErrorEliminacion = "No se pudo eliminar la tarea. Es posibvle que ya no exista.";
                return;
            }

            Tareas.Remove(TareaSeleccionada);
            MostrarModalEliminar = false;
            TareaSeleccionada = null;
        }
        catch (HttpRequestException)
        {
            ErrorEliminacion = "No se pudo conectar con el servidor. Inténtalo nuevamente.";
        }
        catch (TaskCanceledException)
        {
            ErrorEliminacion = "La solucitud tardó demasiado. Inténtalo nuevamente.";
        }
        finally
        {
            Eliminando = false;
        }
    }
}
