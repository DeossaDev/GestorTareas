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

    // primary | neutral | outline | soft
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

    // Cualquier otro atributo (aria-*, data-*) se pasa al <button>
    [Parameter(CaptureUnmatchedValues = true)]
    public Dictionary<string, object>? Atributos { get; set; }

    // El boton principal es el btn base; las demas variantes se agregan como is-*
    private string Clases => Variant switch
    {
        "neutral" => "btn is-neutral",
        "outline" => "btn is-outline",
        "soft" => "btn is-soft",
        _ => "btn"
    };
}
