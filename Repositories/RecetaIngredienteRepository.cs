using AA1_DWES_HugoMarcuello.Models;
using Microsoft.Data.SqlClient;

namespace AA1_DWES_HugoMarcuello.Repositories;

public class RecetaIngredienteRepository : IRecetaIngredienteRepository
{
    private readonly string _connectionString;

    public RecetaIngredienteRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<List<RecetaIngrediente>> GetAllAsync()
    {
        var recetaIngredientes = new List<RecetaIngrediente>();
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            const string query = @"SELECT ri.Id, ri.RecetaId, ri.IngredienteId,
                ri.Cantidad, ri.Unidad, i.Nombre AS NombreIngrediente
                FROM RecetaIngrediente ri
                INNER JOIN Ingrediente i ON i.Id = ri.IngredienteId";
            using (var command = new SqlCommand(query, connection))
            {
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var recetaIngrediente = new RecetaIngrediente
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            RecetaId = Convert.ToInt32(reader["RecetaId"]),
                            IngredienteId = Convert.ToInt32(reader["IngredienteId"]),
                            Cantidad = Convert.ToDecimal(reader["Cantidad"]),
                            Unidad = Convert.ToString(reader["Unidad"]) ?? string.Empty,
                            NombreIngrediente = Convert.ToString(reader["NombreIngrediente"])
                        };
                        recetaIngredientes.Add(recetaIngrediente);
                    }
                }
            }
        }
        return recetaIngredientes;
    }

    public async Task<RecetaIngrediente?> GetByIdAsync(int id)
    {
        RecetaIngrediente recetaIngrediente = null;
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            const string query = @"SELECT ri.Id, ri.RecetaId, ri.IngredienteId,
                ri.Cantidad, ri.Unidad, i.Nombre AS NombreIngrediente
                FROM RecetaIngrediente ri
                INNER JOIN Ingrediente i ON i.Id = ri.IngredienteId
                WHERE ri.Id = @Id";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);
                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        recetaIngrediente = new RecetaIngrediente
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            RecetaId = Convert.ToInt32(reader["RecetaId"]),
                            IngredienteId = Convert.ToInt32(reader["IngredienteId"]),
                            Cantidad = Convert.ToDecimal(reader["Cantidad"]),
                            Unidad = Convert.ToString(reader["Unidad"]) ?? string.Empty,
                            NombreIngrediente = Convert.ToString(reader["NombreIngrediente"])
                        };
                    }
                }
            }
        }
        return recetaIngrediente;
    }

    public async Task<int> AddAsync(RecetaIngrediente recetaIngrediente)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            const string query = @"INSERT INTO RecetaIngrediente
                (RecetaId, IngredienteId, Cantidad, Unidad)
                OUTPUT INSERTED.Id
                VALUES (@RecetaId, @IngredienteId, @Cantidad, @Unidad)";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@RecetaId", recetaIngrediente.RecetaId);
                command.Parameters.AddWithValue("@IngredienteId", recetaIngrediente.IngredienteId);
                command.Parameters.AddWithValue("@Cantidad", recetaIngrediente.Cantidad);
                command.Parameters.AddWithValue("@Unidad", recetaIngrediente.Unidad);
                return (int)(await command.ExecuteScalarAsync() ?? 0);
            }
        }
    }

    public async Task UpdateAsync(RecetaIngrediente recetaIngrediente)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            const string query = @"UPDATE RecetaIngrediente SET RecetaId = @RecetaId,
                IngredienteId = @IngredienteId, Cantidad = @Cantidad, Unidad = @Unidad
                WHERE Id = @Id";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", recetaIngrediente.Id);
                command.Parameters.AddWithValue("@RecetaId", recetaIngrediente.RecetaId);
                command.Parameters.AddWithValue("@IngredienteId", recetaIngrediente.IngredienteId);
                command.Parameters.AddWithValue("@Cantidad", recetaIngrediente.Cantidad);
                command.Parameters.AddWithValue("@Unidad", recetaIngrediente.Unidad);
                await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task DeleteAsync(int id)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            const string query = "DELETE FROM RecetaIngrediente WHERE Id = @Id";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);
                await command.ExecuteNonQueryAsync();
            }
        }
    }
}
