using AA1_DWES_HugoMarcuello.Models;
using Microsoft.Data.SqlClient;

namespace AA1_DWES_HugoMarcuello.Repositories
{
    public class RecetaRepository : IRecetaRepository
    {
        private readonly string _connectionString;

        public RecetaRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<List<Receta>> GetAllAsync()
        {
            var recetas = new List<Receta>();
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "SELECT * FROM Receta";
                using (var command = new SqlCommand(query, connection))
                {
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var receta = new Receta
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Nombre = Convert.ToString(reader["Nombre"]) ?? "Null",
                                Descripcion = Convert.ToString(reader["Descripcion"]) ?? "Null",
                                TiempoPreparacion = Convert.ToInt32(reader["TiempoPreparacion"]),
                                Dificultad = (Dificultad)Convert.ToInt32(reader["Dificultad"]),
                                NumeroPersonas = Convert.ToInt32(reader["NumeroPersonas"]),
                                FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"]),
                                Publicada = Convert.ToBoolean(reader["Publicada"]),
                                ImagenUrl = Convert.ToString(reader["ImagenUrl"]) ?? "Null",
                            };
                            recetas.Add(receta);
                        }
                    }
                }
            }
            return recetas;
        }

        public async Task<Receta?> GetByIdAsync(int id)
        {
            Receta receta = null;
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "SELECT Id, Nombre, Descripcion, TiempoPreparacion, Dificultad, NumeroPersonas, FechaCreacion, Publicada, ImagenUrl FROM Receta WHERE Id = @Id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            receta = new Receta
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Nombre = Convert.ToString(reader["Nombre"]) ?? "Null",
                                Descripcion = Convert.ToString(reader["Descripcion"]) ?? "Null",
                                TiempoPreparacion = Convert.ToInt32(reader["TiempoPreparacion"]),
                                Dificultad = (Dificultad)Convert.ToInt32(reader["Dificultad"]),
                                NumeroPersonas = Convert.ToInt32(reader["NumeroPersonas"]),
                                FechaCreacion = Convert.ToDateTime(reader["FechaCreacion"]),
                                Publicada = Convert.ToBoolean(reader["Publicada"]),
                                ImagenUrl = Convert.ToString(reader["ImagenUrl"]) ?? "Null",
                            };
                        }
                    }
                }
            }
            return receta;
        }

        public async Task<int> AddAsync(Receta receta)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = @"INSERT INTO Receta 
                (Nombre, Descripcion, TiempoPreparacion, Dificultad, 
                NumeroPersonas, Publicada, ImagenUrl)
                OUTPUT INSERTED.Id
                VALUES(@Nombre, @Descripcion, @TiempoPreparacion, @Dificultad, 
                @NumeroPersonas, @Publicada, @ImagenUrl)";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Nombre", receta.Nombre);
                    command.Parameters.AddWithValue("@Descripcion", receta.Descripcion);
                    command.Parameters.AddWithValue("@TiempoPreparacion", receta.TiempoPreparacion);
                    command.Parameters.AddWithValue("@Dificultad", receta.Dificultad);
                    command.Parameters.AddWithValue("@NumeroPersonas", receta.NumeroPersonas);
                    command.Parameters.AddWithValue("@Publicada", receta.Publicada);
                    command.Parameters.AddWithValue("@ImagenUrl", receta.ImagenUrl);
                    return (int)(await command.ExecuteScalarAsync() ?? 0);
                }
            }
        }

        public async Task UpdateAsync(Receta receta)
        {
            try
            {
                using (var connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    string query = @"UPDATE Receta SET Nombre = @Nombre, Descripcion = @Descripcion,
                    TiempoPreparacion = @TiempoPreparacion, Dificultad = @Dificultad,
                    NumeroPersonas = @NumeroPersonas, Publicada = @Publicada,
                    ImagenUrl = @ImagenUrl WHERE Id = @Id";
                    using (var command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Id", receta.Id);
                        command.Parameters.AddWithValue("@Nombre", receta.Nombre);
                        command.Parameters.AddWithValue("@Descripcion", receta.Descripcion);
                        command.Parameters.AddWithValue("@TiempoPreparacion", receta.TiempoPreparacion);
                        command.Parameters.AddWithValue("@Dificultad", receta.Dificultad);
                        command.Parameters.AddWithValue("@NumeroPersonas", receta.NumeroPersonas);
                        command.Parameters.AddWithValue("@Publicada", receta.Publicada);
                        command.Parameters.AddWithValue("@ImagenUrl", receta.ImagenUrl);

                        await command.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine($"Error SQL: {ex.Message}");
            }
        }

        public async Task DeleteAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                string query = "DELETE FROM Receta WHERE Id = @Id";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);

                    await command.ExecuteNonQueryAsync();
                }
            }
        }

    }
}