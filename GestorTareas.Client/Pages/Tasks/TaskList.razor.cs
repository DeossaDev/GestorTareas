using System.Text.Json;
using GestorTareas.Client.Services;
using GestorTareas.Domain.Entities;
using Microsoft.AspNetCore.Components;

namespace GestorTareas.Client.Pages.Tasks;

public partial class TaskList
{
    [Inject]
    private TareaApiService TareaService { get; set; } = default!;

    // Avisos breves de exito/error (toast)
    [Inject]
    private ToastService Toast { get; set; } = default!;

    private List<Tarea> Tareas { get; set; } = [];
    private bool Cargando { get; set; } = true;

    // No cargo la informacion principal: se muestra la vista de error con "Reintentar" (R-47)
    private bool ErrorCarga { get; set; }

    // Tarea que se esta editando en el formulario lateral (null = el formulario esta en modo crear)
    private Tarea? TareaEnEdicion { get; set; }

    // Estado del proceso de eliminación
    private Tarea? TareaSeleccionada { get; set; }
    private bool MostrarModalEliminar { get; set; }
    private bool Eliminando { get; set; }
    private string? ErrorEliminacion { get; set; }

    // Texto del encabezado de la tarjeta: "4 tareas · 1 lista"
    private string Resumen
    {
        get
        {
            var total = Tareas.Count;
            var listas = Tareas.Count(t => t.Completada);

            if (total == 0)
                return "Sin tareas registradas";

            var tareas = total == 1 ? "1 tarea" : $"{total} tareas";
            var estado = listas == 1 ? "1 lista" : $"{listas} listas";
            return $"{tareas} · {estado}";
        }
    }

    protected override async Task OnInitializedAsync()
    {
        await CargarAsync();
    }

    // Carga el listado. Si falla, la pantalla muestra el error y el boton "Reintentar"
    private async Task CargarAsync()
    {
        Cargando = true;
        ErrorCarga = false;

        try
        {
            Tareas = await TareaService.ObtenerTodasAsync();
        }
        // Sin conexion, tiempo agotado, o el servidor respondio algo que no es JSON (por ejemplo,
        // si se abre solo el Client y no el Web)
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or NotSupportedException)
        {
            ErrorCarga = true;
        }
        finally
        {
            Cargando = false;
        }
    }

    // "Editar": manda la tarea al formulario lateral, que pasa a modo edicion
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

        try
        {
            Tareas = await TareaService.ObtenerTodasAsync();
        }
        catch (HttpRequestException)
        {
            Toast.Error("La tarea se guardó, pero no se pudo actualizar la lista. Recarga la página.");
        }
        catch (TaskCanceledException)
        {
            Toast.Error("La tarea se guardó, pero no se pudo actualizar la lista. Recarga la página.");
        }
    }

    // Actualiza la fila al instante y revierte el cambio si el servidor falla
    private async Task AlternarCompletadaAsync(Tarea tarea, bool completada)
    {
        var anterior = tarea.Completada;
        tarea.Completada = completada;

        try
        {
            var cambiada = await TareaService.CambiarEstadoAsync(tarea.Id, completada);

            if (!cambiada)
            {
                tarea.Completada = anterior;
                Toast.Error("No se pudo cambiar el estado de la tarea. Es posible que ya no exista; recarga la página.");
            }
        }
        catch (HttpRequestException)
        {
            tarea.Completada = anterior;
            Toast.Error("No se pudo conectar con el servidor. Inténtalo nuevamente.");
        }
        catch (TaskCanceledException)
        {
            tarea.Completada = anterior;
            Toast.Error("La solicitud tardó demasiado. Inténtalo nuevamente.");
        }
    }

    private void AbrirModalEliminar(Tarea tarea)
    {
        TareaSeleccionada = tarea;
        ErrorEliminacion = null;
        MostrarModalEliminar = true;
    }

    private void CancelarEliminacion()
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
                ErrorEliminacion = "No se pudo eliminar la tarea. Es posible que ya no exista; cierra esta ventana y recarga la página.";
                return;
            }

            // Si se elimino la tarea que se estaba editando, el formulario vuelve a modo crear
            if (TareaEnEdicion?.Id == TareaSeleccionada.Id)
                TareaEnEdicion = null;

            Tareas.Remove(TareaSeleccionada);
            MostrarModalEliminar = false;
            TareaSeleccionada = null;
            Toast.Exito("Tarea eliminada.");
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
