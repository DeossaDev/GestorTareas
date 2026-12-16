/*
 * Logica del componente de boton (AppButton.razor)
 * Se inicializan los atributos-variables del botón.
 */
using Microsoft.AspNetCore.Components;

namespace GestorTareas.Client.Components;

public partial class AppButton
{
    [Parameter]
    public string Text { get; set; } = string.Empty;

    [Parameter]
    public string Variant { get; set; } = "primary";

    [Parameter]
    public string Type { get; set; } = "button";

    [Parameter]
    public bool Disabled { get; set; } = false;

    [Parameter]
    public EventCallback OnClick { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }
}
