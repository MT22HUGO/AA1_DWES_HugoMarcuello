using AA1_DWES_HugoMarcuello.Models;
using Microsoft.Data.SqlClient;

namespace AA1_DWES_HugoMarcuello.Repositories;

public class IngredienteRepository : IIngredienteRepository
{
    private readonly string _connectionString;

    public IngredienteRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<List<Ingrediente>> GetAllAsync()
    {
        var ingredientes = new List<Ingrediente>();
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            const string query = "SELECT Id, Nombre, Descripcion FROM Ingrediente";
            using (var command = new SqlCommand(query, connection))
            {
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var ingrediente = new Ingrediente
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Nombre = Convert.ToString(reader["Nombre"]) ?? "Null",
                            Descripcion = Convert.ToString(reader["Descripcion"]) ?? "Null",
                        };
                        ingredientes.Add(ingrediente);
                    }
                }
            }
        }
        return ingredientes;
    }

    public async Task<Ingrediente?> GetByIdAsync(int id)
    {
        Ingrediente ingrediente = null;
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            const string query = "SELECT Id, Nombre, Descripcion FROM Ingrediente WHERE Id = @Id";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);
                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        ingrediente = new Ingrediente
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Nombre = Convert.ToString(reader["Nombre"]) ?? "Null",
                            Descripcion = Convert.ToString(reader["Descripcion"]) ?? "Null",
                        };
                    }
                }
            }
        }
        return ingrediente;
    }

    public async Task<int> AddAsync(Ingrediente ingrediente)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            const string query = @"INSERT INTO Ingrediente (Nombre, Descripcion)
                OUTPUT INSERTED.Id
                VALUES (@Nombre, @Descripcion)";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Nombre", ingrediente.Nombre);
                command.Parameters.AddWithValue("@Descripcion", ingrediente.Descripcion);
                return (int)(await command.ExecuteScalarAsync() ?? 0);
            }
        }
    }

    public async Task UpdateAsync(Ingrediente ingrediente)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            const string query = @"UPDATE Ingrediente
                SET Nombre = @Nombre, Descripcion = @Descripcion
                WHERE Id = @Id";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", ingrediente.Id);
                command.Parameters.AddWithValue("@Nombre", ingrediente.Nombre);
                command.Parameters.AddWithValue("@Descripcion", ingrediente.Descripcion);
                await command.ExecuteNonQueryAsync();
            }
        }
    }

    public async Task DeleteAsync(int id)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            const string query = "DELETE FROM Ingrediente WHERE Id = @Id";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);
                await command.ExecuteNonQueryAsync();
            }
        }
    }
}