using Dapper;
using Gestor.Tareas.Application.Interfaces;
using Gestor.Tareas.Domain.Entities;
using Microsoft.Data.Sqlite;

namespace GestorTareas.Infrastructure.Repositories;
// 4. Creacion del Repositorio
// El repositorio crea la DB y su inyeccion de datos por medio del DAPPER
//Hereda de ITareaRepository, por eso esta en la obligacion de usar todas sus tareas
public class TareaRepository : ITareaRepository
{
    private readonly string _connectionString;

    public TareaRepository(string connectionString)
    {
        _connectionString = connectionString;
        InicializarBaseDeDatos();
    }

    // Crea el archivo .db y la tabla Tareas automáticamente si no existen
    private void InicializarBaseDeDatos()
    {
        using var conexion = new SqliteConnection(_connectionString);
        conexion.Execute("""
            CREATE TABLE IF NOT EXISTS Tareas (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Titulo TEXT NOT NULL,
                Descripcion TEXT NULL,
                FechaLimite TEXT NULL,
                Completada INTEGER NOT NULL DEFAULT 0
            );
            """);
    }

    public async Task<IEnumerable<Tarea>> ObtenerTodasAsync(string? busqueda = null, bool? completada = null)
    {
        using var conexion = new SqliteConnection(_connectionString);

        var sql = "SELECT Id, Titulo, Descripcion, FechaLimite, Completada FROM Tareas WHERE 1=1";
        var parametros = new DynamicParameters();

        if (!string.IsNullOrWhiteSpace(busqueda))
        {
            sql += " AND Titulo LIKE @Busqueda";
            parametros.Add("Busqueda", $"%{busqueda.Trim()}%");
        }

        if (completada.HasValue)
        {
            sql += " AND Completada = @Completada";
            parametros.Add("Completada", completada.Value ? 1 : 0);
        }

        sql += " ORDER BY Id DESC";

        return await conexion.QueryAsync<Tarea>(sql, parametros);
    }

    public async Task<Tarea?> ObtenerPorIdAsync(int id)
    {
        using var conexion = new SqliteConnection(_connectionString);
        const string sql = "SELECT Id, Titulo, Descripcion, FechaLimite, Completada FROM Tareas WHERE Id = @Id";
        return await conexion.QueryFirstOrDefaultAsync<Tarea>(sql, new { Id = id });
    }

    public async Task<int> CrearAsync(Tarea tarea)
    {
        using var conexion = new SqliteConnection(_connectionString);
        const string sql = """
            INSERT INTO Tareas (Titulo, Descripcion, FechaLimite, Completada)
            VALUES (@Titulo, @Descripcion, @FechaLimite, @Completada);
            SELECT last_insert_rowid();
            """;

        return await conexion.ExecuteScalarAsync<int>(sql, new
        {
            tarea.Titulo,
            tarea.Descripcion,
            FechaLimite = tarea.FechaLimite?.ToString("yyyy-MM-dd"),
            Completada = tarea.Completada ? 1 : 0
        });
    }

    public async Task<bool> ActualizarAsync(Tarea tarea)
    {
        using var conexion = new SqliteConnection(_connectionString);
        const string sql = """
            UPDATE Tareas
            SET Titulo = @Titulo,
                Descripcion = @Descripcion,
                FechaLimite = @FechaLimite,
                Completada = @Completada
            WHERE Id = @Id;
            """;

        var filas = await conexion.ExecuteAsync(sql, new
        {
            tarea.Id,
            tarea.Titulo,
            tarea.Descripcion,
            FechaLimite = tarea.FechaLimite?.ToString("yyyy-MM-dd"),
            Completada = tarea.Completada ? 1 : 0
        });

        return filas > 0;
    }

    public async Task<bool> CambiarEstadoAsync(int id, bool completada)
    {
        using var conexion = new SqliteConnection(_connectionString);
        const string sql = "UPDATE Tareas SET Completada = @Completada WHERE Id = @Id;";
        var filas = await conexion.ExecuteAsync(sql, new { Id = id, Completada = completada ? 1 : 0 });
        return filas > 0;
    }

    public async Task<bool> EliminarAsync(int id)
    {
        using var conexion = new SqliteConnection(_connectionString);
        const string sql = "DELETE FROM Tareas WHERE Id = @Id;";
        var filas = await conexion.ExecuteAsync(sql, new { Id = id });
        return filas > 0;
    }

    public Task<object?> ObtenerTodasAsync(string busqueda, object completada)
    {
        throw new NotImplementedException();
    }
}
