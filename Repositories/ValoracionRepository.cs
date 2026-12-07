using AA1_DWES_HugoMarcuello.Models;
using Microsoft.Data.SqlClient;

namespace AA1_DWES_HugoMarcuello.Repositories;

public class ValoracionRepository : IValoracionRepository
{
    private readonly string _connectionString;

    public ValoracionRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<List<Valoracion>> GetAllAsync()
    {
        var valoraciones = new List<Valoracion>();
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            const string query = @"SELECT Id, RecetaId, Puntuacion, Comentario, Fecha
                FROM Valoracion";
            using (var command = new SqlCommand(query, connection))
            {
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var valoracion = new Valoracion
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            RecetaId = Convert.ToInt32(reader["RecetaId"]),
                            Puntuacion = Convert.ToInt32(reader["Puntuacion"]),
                            Comentario = Convert.ToString(reader["comentario"]) ?? "Null",
                            Fecha = Convert.ToDateTime(reader["Fecha"])
                        };
                        valoraciones.Add(valoracion);

                    }
                }
            }
        }
        return valoraciones;
    }

    public async Task<Valoracion?> GetByIdAsync(int id)
    {
        Valoracion valoracion = null;
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            const string query = @"SELECT Id, RecetaId, Puntuacion, Comentario, Fecha
                FROM Valoracion WHERE Id = @Id";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);
                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        valoracion = new Valoracion
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            RecetaId = Convert.ToInt32(reader["RecetaId"]),
                            Puntuacion = Convert.ToInt32(reader["Puntuacion"]),
                            Comentario = Convert.ToString(reader["comentario"]) ?? "Null",
                            Fecha = Convert.ToDateTime(reader["Fecha"])
                        };
                    }
                }
            }
        }
        return valoracion;
    }

    public async Task<int> AddAsync(Valoracion valoracion)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            const string query = @"INSERT INTO Valoracion (RecetaId, Puntuacion, Comentario)
                OUTPUT INSERTED.Id
                VALUES (@RecetaId, @Puntuacion, @Comentario)";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@RecetaId", valoracion.RecetaId);
                command.Parameters.AddWithValue("@Puntuacion", valoracion.Puntuacion);
                command.Parameters.AddWithValue("@Comentario", valoracion.Comentario);
                return (int)(await command.ExecuteScalarAsync() ?? 0);
            }
        }
    }

    public async Task UpdateAsync(Valoracion valoracion)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            const string query = @"UPDATE Valoracion SET RecetaId = @RecetaId,
                Puntuacion = @Puntuacion, Comentario = @Comentario WHERE Id = @Id";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", valoracion.Id);
                command.Parameters.AddWithValue("@RecetaId", valoracion.RecetaId);
                command.Parameters.AddWithValue("@Puntuacion", valoracion.Puntuacion);
                command.Parameters.AddWithValue("@Comentario", valoracion.Comentario);
                await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task DeleteAsync(int id)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            const string query = "DELETE FROM Valoracion WHERE Id = @Id";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);
                await command.ExecuteNonQueryAsync();
            }
        }
    }
}
