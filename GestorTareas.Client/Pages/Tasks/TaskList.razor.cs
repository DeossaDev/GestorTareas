using GestorTareas.Client.Services;
using GestorTareas.Domain.Entities;
using Microsoft.AspNetCore.Components;

namespace GestorTareas.Client.Pages.Tasks;

public partial class TaskList
{
    [Inject]
    private TareaApiService TareaService { get; set; } = default!;

    private List<Tarea> Tareas { get; set; } = [];
    private bool Cargando { get; set; } = true;

    // Tarea que se esta editando en el formulario lateral (null = el formulario esta en modo crear)
    private Tarea? TareaEnEdicion { get; set; }

    // Estado del proceso de eliminación
    private Tarea? TareaSeleccionada { get; set; }
    private bool MostrarModalEliminar { get; set; }
    private bool Eliminando { get; set; }
    private String? ErrorEliminacion { get; set; }

    // Error al marcar/desmarcar una tarea como lista
    private string? ErrorEstado { get; set; }

    protected override async Task OnInitializedAsync()
    {
        Tareas = await TareaService.ObtenerTodasAsync();
        Cargando = false;
    }

    // "Actualizar Tarea": manda la tarea al formulario lateral, que pasa a modo edicion
    private void IniciarEdicion(Tarea tarea)
    {
        TareaEnEdicion = tarea;
    }

    // El formulario avisa que el usuario cancelo la edicion: vuelve a modo crear
    private void CancelarEdicion()
    {
        TareaEnEdicion = null;
    }

    // El formulario avisa que guardo (crear o editar): vuelve a modo crear y recarga la lista
    private async Task AlGuardarAsync()
    {
        TareaEnEdicion = null;
        Tareas = await TareaService.ObtenerTodasAsync();
    }

    // Actualiza la tarjeta al instante y revierte el cambio si el servidor falla
    private async Task AlternarCompletadaAsync(Tarea tarea, bool completada)
    {
        ErrorEstado = null;
        var anterior = tarea.Completada;
        tarea.Completada = completada;

        try
        {
            var cambiada = await TareaService.CambiarEstadoAsync(tarea.Id, completada);

            if (!cambiada)
            {
                tarea.Completada = anterior;
                ErrorEstado = "No se pudo cambiar el estado de la tarea. Es posible que ya no exista.";
            }
        }
        catch (HttpRequestException)
        {
            tarea.Completada = anterior;
            ErrorEstado = "No se pudo conectar con el servidor. Inténtalo nuevamente.";
        }
        catch (TaskCanceledException)
        {
            tarea.Completada = anterior;
            ErrorEstado = "La solicitud tardó demasiado. Inténtalo nuevamente.";
        }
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
                ErrorEliminacion = "No se pudo eliminar la tarea. Es posible que ya no exista.";
                return;
            }

            // Si se elimino la tarea que se estaba editando, el formulario vuelve a modo crear
            if (TareaEnEdicion?.Id == TareaSeleccionada.Id)
                TareaEnEdicion = null;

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
            ErrorEliminacion = "La solicitud tardó demasiado. Inténtalo nuevamente.";
        }
        finally
        {
            Eliminando = false;
        }
    }
}
