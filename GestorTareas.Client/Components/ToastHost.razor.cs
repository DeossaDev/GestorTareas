using GestorTareas.Client.Services;
using Microsoft.AspNetCore.Components;

namespace GestorTareas.Client.Components;

// Logica de ToastHost.razor
public partial class ToastHost : IDisposable
{
    // Duracion visible y de la animacion de salida (R-41)
    private static readonly TimeSpan Duracion = TimeSpan.FromSeconds(4);
    private static readonly TimeSpan Salida = TimeSpan.FromMilliseconds(200);

    [Inject]
    private ToastService Servicio { get; set; } = default!;

    private List<ToastActivo> Toasts { get; } = [];

    // Un toast en pantalla: su mensaje y el temporizador que lo cierra
    private sealed class ToastActivo
    {
        public required ToastMensaje Mensaje { get; init; }
        public bool Saliendo { get; set; }
        public CancellationTokenSource? Temporizador { get; set; }
    }

    protected override void OnInitialized()
    {
        Servicio.Mostrado += AlMostrar;
    }

    private void AlMostrar(ToastMensaje mensaje)
    {
        // El evento puede llegar fuera del ciclo de render: InvokeAsync lo devuelve al hilo de la UI
        _ = InvokeAsync(() =>
        {
            var toast = new ToastActivo { Mensaje = mensaje };
            Toasts.Add(toast);
            Programar(toast);
            StateHasChanged();
        });
    }

    // Cierra el toast solo cuando pasan 4 s
    private void Programar(ToastActivo toast)
    {
        toast.Temporizador?.Cancel();
        toast.Temporizador = new CancellationTokenSource();
        _ = CerrarTrasAsync(toast, toast.Temporizador.Token);
    }

    private async Task CerrarTrasAsync(ToastActivo toast, CancellationToken token)
    {
        try
        {
            await Task.Delay(Duracion, token);
            await InvokeAsync(() => CerrarAsync(toast));
        }
        catch (TaskCanceledException)
        {
            // Se pauso (puntero o foco encima) o se cerro a mano: no hay nada que hacer
        }
    }

    // Puntero o foco encima: se detiene el conteo
    private void Pausar(ToastActivo toast)
    {
        toast.Temporizador?.Cancel();
    }

    // Puntero o foco fuera: vuelve a contar los 4 s
    private void Reanudar(ToastActivo toast)
    {
        if (!toast.Saliendo)
            Programar(toast);
    }

    private async Task CerrarAsync(ToastActivo toast)
    {
        if (toast.Saliendo)
            return;

        toast.Temporizador?.Cancel();
        toast.Saliendo = true;
        StateHasChanged();

        await Task.Delay(Salida);
        Toasts.Remove(toast);
        StateHasChanged();
    }

    public void Dispose()
    {
        Servicio.Mostrado -= AlMostrar;

        foreach (var toast in Toasts)
            toast.Temporizador?.Cancel();
    }
}
