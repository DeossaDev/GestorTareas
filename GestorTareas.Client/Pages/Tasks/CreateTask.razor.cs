using GestorTareas.Domain.DTOs;
using GestorTareas.Client.Services;
using Microsoft.AspNetCore.Components;

namespace GestorTareas.Client.Pages.Tasks;

public partial class CreateTask
{
    [Inject]
    private TareaApiService TareaService { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    // Propiedades conectadas con @bind a los inputs del .razor
    private string Nombre { get; set; } = string.Empty;
    private string? Descripcion { get; set; }
    private DateTime? FechaLimite { get; set; }

    // Método conectado al OnClick del AppButton
    private async Task CrearTarea()
    {
        if (string.IsNullOrWhiteSpace(Nombre))
            return;

        var request = new CrearTareaRequest(Nombre, Descripcion, FechaLimite);
        var creada = await TareaService.CrearAsync(request);

        if (creada)
        {
            Navigation.NavigateTo("tareas");
        }
    }
}
