using System;
using System.Data.SqlClient;
using System.Threading.Tasks;
using RepoDb;

namespace Lab3_REGInventario.Data
{
    public static class DatabaseHelper
    {
        public static string ConnectionString { get; set; }

        public static async Task InitializeDatabaseAsync()
        {
            using (var connection = new SqlConnection(ConnectionString))
            {
                try
                {
                    await connection.EnsureOpenAsync();

                    // Crear tabla Usuarios
                    var createUsuariosTable = @"
                        IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Usuarios]') AND type in (N'U'))
                        BEGIN
                            CREATE TABLE [dbo].[Usuarios](
                                [Id] [int] IDENTITY(1,1) PRIMARY KEY,
                                [NombreUsuario] [nvarchar](50) NOT NULL,
                                [Contraseña] [nvarchar](100) NOT NULL
                            )
                        END";

                    await connection.ExecuteNonQueryAsync(createUsuariosTable);

                    // Crear tabla Productos
                    var createProductosTable = @"
                        IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Productos]') AND type in (N'U'))
                        BEGIN
                            CREATE TABLE [dbo].[Productos](
                                [Id] [int] IDENTITY(1,1) PRIMARY KEY,
                                [Nombre] [nvarchar](100) NOT NULL,
                                [Codigo] [nvarchar](50) NOT NULL,
                                [Categoria] [nvarchar](50) NOT NULL,
                                [PrecioUnitario] [decimal](18,2) NOT NULL,
                                [Cantidad] [int] NOT NULL,
                                [StockMinimo] [int] NOT NULL
                            )
                        END";

                    await connection.ExecuteNonQueryAsync(createProductosTable);

                    // Insertar usuario por defecto si no existe
                    var checkUsuario = "SELECT COUNT(*) FROM Usuarios WHERE NombreUsuario = 'admin'";
                    var countResult = await connection.ExecuteScalarAsync<object>(checkUsuario);
                    var count = countResult != null ? Convert.ToInt32(countResult) : 0;
                    
                    if (count == 0)
                    {
                        var insertUsuario = "INSERT INTO Usuarios (NombreUsuario, Contraseña) VALUES ('admin', 'admin123')";
                        await connection.ExecuteNonQueryAsync(insertUsuario);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error al inicializar la base de datos: {ex.Message}", ex);
                }
            }
        }
    }
}

