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

    // Avisos breves de exito/error (toast)
    [Inject]
    private ToastService Toast { get; set; } = default!;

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

    // Error de un dato: va junto al campo que lo provoca (R-60)
    private string? ErrorTitulo { get; set; }

    // Referencia al input para devolverle el foco cuando falta el titulo
    private ElementReference _tituloInput;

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
        ErrorTitulo = null;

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

        ErrorTitulo = null;

        if (string.IsNullOrWhiteSpace(Titulo))
        {
            ErrorTitulo = "El título es obligatorio. Escribe un nombre para la tarea.";
            await _tituloInput.FocusAsync();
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

            // La pantalla sigue siendo util: el error va en un toast que dice que hacer (R-59)
            if (!exito)
            {
                Toast.Error("No se pudo guardar la tarea. Revisa los datos e inténtalo nuevamente.");
                return;
            }

            var eraEdicion = EsEdicion;

            // En modo crear seguimos en "crear": se vacian los campos.
            // En modo editar, el padre pone TareaEnEdicion en null y OnParametersSet los limpia.
            if (!eraEdicion)
                LimpiarCampos();

            Toast.Exito(eraEdicion ? "Cambios guardados." : "Tarea creada.");
            await OnGuardada.InvokeAsync();
        }
        catch (HttpRequestException)
        {
            Toast.Error("No se pudo conectar con el servidor. Inténtalo nuevamente.");
        }
        catch (TaskCanceledException)
        {
            Toast.Error("La solicitud tardó demasiado. Inténtalo nuevamente.");
        }
        finally
        {
            Guardando = false;
        }
    }
}
