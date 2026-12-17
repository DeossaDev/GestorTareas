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

    public async Task<bool> CrearAsync(CrearTareaRequest request)
    {
        var respuesta = await _http.PostAsJsonAsync("api/tareas", request);
        return respuesta.IsSuccessStatusCode;
    }

    public async Task<List<Tarea>> ObtenerTodasAsync()
    {
        return await _http.GetFromJsonAsync<List<Tarea>>("/api/tareas") ?? [];
    }

    public async Task<bool> EliminarAsync(int id)
    {
        var respuesta = await _http.DeleteAsync($"api/tareas/{id}");
        return respuesta.IsSuccessStatusCode;
    }
}
