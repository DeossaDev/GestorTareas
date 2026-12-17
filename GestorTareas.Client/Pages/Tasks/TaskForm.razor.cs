using GestorTareas.Domain.DTOs;
using GestorTareas.Domain.Entities;
using GestorTareas.Client.Services;
using Microsoft.AspNetCore.Components;

namespace GestorTareas.Client.Pages.Tasks;

//Aca va toda la logica del formulario
public partial class TaskForm
{
    // Inject es para traer objetos ya armados
    [Inject]
    private TareaApiService TareaService { get; set; } = default!;

    // [Parameter] = datos que el componente padre (TaskList) le pasa al formulario, como el context de un template en Django
    // null = modo crear | con tarea = modo editar
    [Parameter]
    public Tarea? TareaEnEdicion { get; set; }

    // EventCallback = el formulario "avisa" al padre cuando pasa algo
    [Parameter]
    public EventCallback OnGuardada { get; set; }

    [Parameter]
    public EventCallback OnCancelar { get; set; }

    private bool EsEdicion => TareaEnEdicion is not null;

    // Propiedades conectadas con @bind a los inputs del .razor
    private string Titulo { get; set; } = string.Empty;
    private string? Descripcion { get; set; }
    private DateTime? FechaLimite { get; set; }

    private bool Guardando { get; set; }
    private string? ErrorMensaje { get; set; }

    // Id de la tarea cuyos datos estan cargados ahora mismo en los inputs
    private int? _idCargado;

    // Se ejecuta cada vez que el padre cambia los parametros.
    // Solo recargamos los inputs cuando CAMBIA la tarea, para no pisar lo que el usuario esta escribiendo.
    protected override void OnParametersSet()
    {
        var idActual = TareaEnEdicion?.Id;
        if (idActual == _idCargado)
            return;

        _idCargado = idActual;
        ErrorMensaje = null;

        if (TareaEnEdicion is null)
        {
            LimpiarCampos();
        }
        else
        {
            Titulo = TareaEnEdicion.Titulo;
            Descripcion = TareaEnEdicion.Descripcion;
            FechaLimite = TareaEnEdicion.FechaLimite;
        }
    }

    private void LimpiarCampos()
    {
        Titulo = string.Empty;
        Descripcion = null;
        FechaLimite = null;
    }

    private async Task CancelarEdicion()
    {
        await OnCancelar.InvokeAsync();
    }

    // Método conectado al OnClick del AppButton
    private async Task GuardarTarea()
    {
        if (Guardando)
            return;

        ErrorMensaje = null;

        if (string.IsNullOrWhiteSpace(Titulo))
        {
            ErrorMensaje = "El título es obligatorio.";
            return;
        }

        Guardando = true;

        try
        {
            bool exito;

            if (EsEdicion)
            {
                // Completada se lee de la tarea actual (no de un campo copiado), porque
                // el checkbox de la lista puede haberla cambiado mientras se edita.
                var tareaEditada = new ActualizarTareaRequest(Titulo, Descripcion, FechaLimite, TareaEnEdicion!.Completada);
                exito = await TareaService.ActualizarAsync(TareaEnEdicion.Id, tareaEditada);
            }
            else
            {
                var nuevaTarea = new CrearTareaRequest(Titulo, Descripcion, FechaLimite);
                exito = await TareaService.CrearAsync(nuevaTarea);
            }

            if (!exito)
            {
                ErrorMensaje = "No se pudo guardar la tarea. Inténtalo nuevamente.";
                return;
            }

            // En modo crear seguimos en "crear": se vacian los campos.
            // En modo editar, el padre pone TareaEnEdicion en null y OnParametersSet los limpia.
            if (!EsEdicion)
                LimpiarCampos();

            await OnGuardada.InvokeAsync();
        }
        catch (HttpRequestException)
        {
            ErrorMensaje = "No se pudo conectar con el servidor. Inténtalo nuevamente.";
        }
        catch (TaskCanceledException)
        {
            ErrorMensaje = "La solicitud tardó demasiado. Inténtalo nuevamente.";
        }
        finally
        {
            Guardando = false;
        }
    }
}
