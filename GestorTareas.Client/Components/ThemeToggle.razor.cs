using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace GestorTareas.Client.Components;

// Logica del boton de tema (ThemeToggle.razor)
public partial class ThemeToggle : IAsyncDisposable
{
    [Inject]
    private IJSRuntime JS { get; set; } = default!;

    private IJSObjectReference? _modulo;

    // El tema real lo fija el script de index.html antes de pintar; aqui solo se lee
    private bool Oscuro { get; set; }

    private string Etiqueta => Oscuro ? "Cambiar a tema claro" : "Cambiar a tema oscuro";

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!firstRender)
            return;

        _modulo = await JS.InvokeAsync<IJSObjectReference>("import", "./Components/ThemeToggle.razor.js");
        Oscuro = await _modulo.InvokeAsync<string>("obtener") == "dark";
        StateHasChanged();
    }

    private async Task AlternarAsync()
    {
        if (_modulo is null)
            return;

        Oscuro = await _modulo.InvokeAsync<string>("alternar") == "dark";
    }

    public async ValueTask DisposeAsync()
    {
        if (_modulo is not null)
            await _modulo.DisposeAsync();
    }
}
