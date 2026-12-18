using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace GestorTareas.Client.Components;

// Logica de ConfirmDialog.razor
public partial class ConfirmDialog : IAsyncDisposable
{
    [Inject]
    private IJSRuntime JS { get; set; } = default!;

    // El padre decide cuando se muestra
    [Parameter]
    public bool Visible { get; set; }

    [Parameter]
    public string Title { get; set; } = string.Empty;

    // Texto del boton que confirma: dice lo que hara, no "Aceptar" (R-67)
    [Parameter]
    public string ConfirmText { get; set; } = "Confirmar";

    // Texto del boton mientras se ejecuta la accion
    [Parameter]
    public string BusyText { get; set; } = "Procesando…";

    // Mientras la accion se ejecuta no se puede cerrar ni repetir
    [Parameter]
    public bool Busy { get; set; }

    [Parameter]
    public string? ErrorMessage { get; set; }

    // Mensaje: la consecuencia de confirmar
    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public EventCallback OnConfirm { get; set; }

    [Parameter]
    public EventCallback OnCancel { get; set; }

    private ElementReference _dialogo;
    private IJSObjectReference? _modulo;

    // Para detectar el momento en que la ventana se abre o se cierra
    private bool _abierto;

    // Mueve el foco: al abrir entra a la ventana; al cerrar vuelve a quien la abrio (R-68)
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (Visible == _abierto)
            return;

        _abierto = Visible;
        _modulo ??= await JS.InvokeAsync<IJSObjectReference>("import", "./Components/ConfirmDialog.razor.js");

        if (Visible)
            await _modulo.InvokeVoidAsync("abrir", _dialogo);
        else
            await _modulo.InvokeVoidAsync("cerrar");
    }

    private async Task CancelarAsync()
    {
        if (Busy)
            return;

        await OnCancel.InvokeAsync();
    }

    private async Task ConfirmarAsync()
    {
        if (Busy)
            return;

        await OnConfirm.InvokeAsync();
    }

    // Esc cierra la ventana
    private async Task AlPresionarTeclaAsync(KeyboardEventArgs e)
    {
        if (e.Key == "Escape")
            await CancelarAsync();
    }

    public async ValueTask DisposeAsync()
    {
        if (_modulo is not null)
            await _modulo.DisposeAsync();
    }
}
