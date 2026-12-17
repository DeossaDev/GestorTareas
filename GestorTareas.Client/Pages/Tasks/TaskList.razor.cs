using GestorTareas.Client.Services;
using GestorTareas.Domain.Entities;
using Microsoft.AspNetCore.Components;

namespace GestorTareas.Client.Pages.Tasks;

public partial class TaskList
{
    [Inject]
    private TareaApiService TareaService { get; set; } = default!;
    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    private List<Tarea> Tareas { get; set; } = [];
    private bool Cargando { get; set; } = true;

    protected override async Task OnInitializedAsync()
    {
        Tareas = await TareaService.ObtenerTodasAsync();
        Cargando = false;
    }
}
