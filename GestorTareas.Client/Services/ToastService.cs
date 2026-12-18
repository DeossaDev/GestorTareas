namespace GestorTareas.Client.Services;

public enum ToastTipo
{
    Exito,
    Error
}

public sealed record ToastMensaje(Guid Id, ToastTipo Tipo, string Texto);

// Avisos breves (toast). Cualquier componente lo inyecta y ToastHost los pinta.
// - Exito: termino bien y no hay nada mas que hacer. (R-58)
// - Error: fallo una accion y la pantalla sigue siendo util; dice que hacer. (R-59)
public sealed class ToastService
{
    // ToastHost se suscribe a este evento
    public event Action<ToastMensaje>? Mostrado;

    public void Exito(string texto) => Publicar(ToastTipo.Exito, texto);

    public void Error(string texto) => Publicar(ToastTipo.Error, texto);

    private void Publicar(ToastTipo tipo, string texto)
    {
        Mostrado?.Invoke(new ToastMensaje(Guid.NewGuid(), tipo, texto));
    }
}
