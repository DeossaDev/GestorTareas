using GestorTareas.Domain.Entities;
using GestorTareas.Infrastructure.Repositories;
using Microsoft.Data.Sqlite;

namespace GestorTareas.Tests;

// Cada test usa su propio archivo .db temporal, asi no toca tareas.db real
public class TareaRepositoryCambiarEstadoTests : IDisposable
{
    private readonly string _rutaDb = Path.Combine(Path.GetTempPath(), $"tareas-test-{Guid.NewGuid():N}.db");
    private readonly TareaRepository _repo;

    public TareaRepositoryCambiarEstadoTests()
    {
        _repo = new TareaRepository($"Data Source={_rutaDb}");
    }

    [Fact]
    public async Task CambiarEstadoAsync_MarcaLaTareaComoCompletada()
    {
        var id = await _repo.CrearAsync(new Tarea { Titulo = "Tarea de prueba" });

        var cambiada = await _repo.CambiarEstadoAsync(id, true);

        Assert.True(cambiada);
        var tarea = await _repo.ObtenerPorIdAsync(id);
        Assert.NotNull(tarea);
        Assert.True(tarea.Completada);
    }

    [Fact]
    public async Task CambiarEstadoAsync_DesmarcaUnaTareaCompletada()
    {
        var id = await _repo.CrearAsync(new Tarea { Titulo = "Tarea de prueba", Completada = true });

        var cambiada = await _repo.CambiarEstadoAsync(id, false);

        Assert.True(cambiada);
        var tarea = await _repo.ObtenerPorIdAsync(id);
        Assert.NotNull(tarea);
        Assert.False(tarea.Completada);
    }

    [Fact]
    public async Task CambiarEstadoAsync_SoloModificaLaTareaIndicada()
    {
        var id1 = await _repo.CrearAsync(new Tarea { Titulo = "Primera" });
        var id2 = await _repo.CrearAsync(new Tarea { Titulo = "Segunda" });

        await _repo.CambiarEstadoAsync(id1, true);

        var segunda = await _repo.ObtenerPorIdAsync(id2);
        Assert.NotNull(segunda);
        Assert.False(segunda.Completada);
    }

    [Fact]
    public async Task CambiarEstadoAsync_DevuelveFalseSiLaTareaNoExiste()
    {
        var cambiada = await _repo.CambiarEstadoAsync(999, true);

        Assert.False(cambiada);
    }

    public void Dispose()
    {
        // Sqlite mantiene conexiones en pool y bloquea el archivo hasta liberarlas
        SqliteConnection.ClearAllPools();
        if (File.Exists(_rutaDb))
            File.Delete(_rutaDb);
    }
}
