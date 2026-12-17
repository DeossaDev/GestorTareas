using GestorTareas.Domain.DTOs;
using GestorTareas.Domain.Entities;
using System.Net.Http.Json;

namespace GestorTareas.Client.Services;

// Habla con la API del servidor (Web) por HTTP
public class TareaApiService
{
    private readonly HttpClient _http;

    public TareaApiService(HttpClient http)
    {
        _http = http;
    }

    public async Task<bool> CrearAsync(CrearTareaRequest NuevaTarea)
    {   //Convierte mi objeto Request(Titulo,Descripcion,FechaLimite) A JSON y lo envia
        var respuesta = await _http.PostAsJsonAsync("api/tareas", NuevaTarea);
        return respuesta.IsSuccessStatusCode;
    }

    public async Task<List<Tarea>> ObtenerTodasAsync()
    {
        return await _http.GetFromJsonAsync<List<Tarea>>("/api/tareas") ?? [];
    }

    public async Task<bool> ActualizarAsync(int id, ActualizarTareaRequest TareaEditada)
    {
        var respuesta = await _http.PutAsJsonAsync($"api/tareas/{id}", TareaEditada);
        return respuesta.IsSuccessStatusCode;
    }

    public async Task<TareaDto?> ObtenerPorIdAsync(int id)
    {
        return await _http.GetFromJsonAsync<TareaDto>($"api/tareas/{id}");
    }


    public async Task<bool> CambiarEstadoAsync(int id, bool completada)
    {
        var respuesta = await _http.PatchAsJsonAsync($"api/tareas/{id}/estado", new CambiarEstadoRequest(completada));
        return respuesta.IsSuccessStatusCode;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var respuesta = await _http.DeleteAsync($"api/tareas/{id}");
        return respuesta.IsSuccessStatusCode;
    }
}
