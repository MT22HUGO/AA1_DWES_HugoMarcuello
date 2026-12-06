using AA1_DWES_HugoMarcuello.Models;
using Microsoft.Data.SqlClient;

namespace AA1_DWES_HugoMarcuello.Repositories;

public class PasoRepository : IPasoRepository
{
    private readonly string _connectionString;

    public PasoRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<List<Paso>> GetAllAsync()
    {
        var pasos = new List<Paso>();
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            const string query = @"SELECT Id, RecetaId, NumeroPaso, Instrucciones, TiempoEstimado
                FROM Paso";
            using (var command = new SqlCommand(query, connection))
            {
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var paso = new Paso
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            RecetaId = Convert.ToInt32(reader["RecetaId"]),
                            NumeroPaso = Convert.ToInt32(reader["NumeroPaso"]),
                            Instrucciones = Convert.ToString(reader["Instrucciones"]) ?? string.Empty,
                            TiempoEstimado = Convert.ToInt32(reader["TiempoEstimado"])
                        };
                        pasos.Add(paso);
                    }
                }
            }
        }

        return pasos;
    }

    public async Task<Paso?> GetByIdAsync(int id)
    {
        Paso paso = null;
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            const string query = @"SELECT Id, RecetaId, NumeroPaso, Instrucciones, TiempoEstimado
                FROM Paso WHERE Id = @Id";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);
                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        paso = new Paso
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            RecetaId = Convert.ToInt32(reader["RecetaId"]),
                            NumeroPaso = Convert.ToInt32(reader["NumeroPaso"]),
                            Instrucciones = Convert.ToString(reader["Instrucciones"]) ?? string.Empty,
                            TiempoEstimado = Convert.ToInt32(reader["TiempoEstimado"])
                        };
                    }
                }
            }
        }
        return paso;
    }

    public async Task<int> AddAsync(Paso paso)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            const string query = @"INSERT INTO Paso
                (RecetaId, NumeroPaso, Instrucciones, TiempoEstimado)
                OUTPUT INSERTED.Id
                VALUES (@RecetaId, @NumeroPaso, @Instrucciones, @TiempoEstimado)";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@RecetaId", paso.RecetaId);
                command.Parameters.AddWithValue("@NumeroPaso", paso.NumeroPaso);
                command.Parameters.AddWithValue("@Instrucciones", paso.Instrucciones);
                command.Parameters.AddWithValue("@TiempoEstimado", paso.TiempoEstimado);
                return (int)(await command.ExecuteScalarAsync() ?? 0);
            }
        }
    }

    public async Task UpdateAsync(Paso paso)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            const string query = @"UPDATE Paso SET RecetaId = @RecetaId,
                NumeroPaso = @NumeroPaso, Instrucciones = @Instrucciones,
                TiempoEstimado = @TiempoEstimado WHERE Id = @Id";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", paso.Id);
                command.Parameters.AddWithValue("@RecetaId", paso.RecetaId);
                command.Parameters.AddWithValue("@NumeroPaso", paso.NumeroPaso);
                command.Parameters.AddWithValue("@Instrucciones", paso.Instrucciones);
                command.Parameters.AddWithValue("@TiempoEstimado", paso.TiempoEstimado);
                await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task DeleteAsync(int id)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            const string query = "DELETE FROM Paso WHERE Id = @Id";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);
                await command.ExecuteNonQueryAsync();
            }
        }
    }
}
