/*
 * Logica de la pagina de inicio (Home.razor)
 */
using Microsoft.AspNetCore.Components;

namespace GestorTareas.Client.Pages;

public partial class Home
{
    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    private void GoViewTasks()
    {
        Navigation.NavigateTo("tareas");
    }

    private void GoToCreateTask()
    {
        Navigation.NavigateTo("tareas/crear");
    }
}
