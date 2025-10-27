using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using UAIStore.Entity;

namespace UAIStore.DAL
{
    public class AplicacionDAL : BaseDAL
    {
        public int Insertar(Aplicacion aplicacion)
        {
            int idGenerado = 0;

            using (SqlConnection conexion = CreateConnection())
            {
                string query = @"INSERT INTO Aplicacion (Titulo, Descripcion, Desarrolladora, Precio, IdCategoria)
                               VALUES (@Titulo, @Descripcion, @Desarrolladora, @Precio, @IdCategoria);
                               SELECT SCOPE_IDENTITY();";

                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@Titulo", aplicacion.Titulo);
                    comando.Parameters.AddWithValue("@Descripcion", aplicacion.Descripcion);
                    comando.Parameters.AddWithValue("@Desarrolladora", aplicacion.Desarrolladora);
                    comando.Parameters.AddWithValue("@Precio", aplicacion.Precio);
                    comando.Parameters.AddWithValue("@IdCategoria", aplicacion.IdCategoria);

                    try
                    {
                        conexion.Open();
                        idGenerado = Convert.ToInt32(comando.ExecuteScalar());
                    }
                    catch (SqlException ex)
                    {
                        throw new Exception("Error al insertar la aplicación en la base de datos", ex);
                    }
                }
            }

            return idGenerado;
        }

        public void InsertarMultiple(List<Aplicacion> aplicaciones)
        {
            using (SqlConnection conexion = CreateConnection())
            {
                conexion.Open();
                SqlTransaction transaccion = conexion.BeginTransaction();

                try
                {
                    foreach (Aplicacion aplicacion in aplicaciones)
                    {
                        string query = @"INSERT INTO Aplicacion (Titulo, Descripcion, Desarrolladora, Precio, IdCategoria)
                                       VALUES (@Titulo, @Descripcion, @Desarrolladora, @Precio, @IdCategoria)";

                        using (SqlCommand comando = new SqlCommand(query, conexion, transaccion))
                        {
                            comando.Parameters.AddWithValue("@Titulo", aplicacion.Titulo);
                            comando.Parameters.AddWithValue("@Descripcion", aplicacion.Descripcion);
                            comando.Parameters.AddWithValue("@Desarrolladora", aplicacion.Desarrolladora);
                            comando.Parameters.AddWithValue("@Precio", aplicacion.Precio);
                            comando.Parameters.AddWithValue("@IdCategoria", aplicacion.IdCategoria);

                            comando.ExecuteNonQuery();
                        }
                    }

                    transaccion.Commit();
                }
                catch (Exception ex)
                {
                    transaccion.Rollback();
                    throw new Exception("Error al insertar múltiples aplicaciones. Todos los cambios han sido revertidos", ex);
                }
                finally
                {
                    transaccion.Dispose();
                }
            }
        }

        public void Actualizar(Aplicacion aplicacion)
        {
            using (SqlConnection conexion = CreateConnection())
            {
                string query = @"UPDATE Aplicacion 
                               SET Titulo = @Titulo, Descripcion = @Descripcion, 
                                   Desarrolladora = @Desarrolladora, Precio = @Precio, 
                                   IdCategoria = @IdCategoria
                               WHERE Id = @Id";

                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@Id", aplicacion.Id);
                    comando.Parameters.AddWithValue("@Titulo", aplicacion.Titulo);
                    comando.Parameters.AddWithValue("@Descripcion", aplicacion.Descripcion);
                    comando.Parameters.AddWithValue("@Desarrolladora", aplicacion.Desarrolladora);
                    comando.Parameters.AddWithValue("@Precio", aplicacion.Precio);
                    comando.Parameters.AddWithValue("@IdCategoria", aplicacion.IdCategoria);

                    try
                    {
                        conexion.Open();
                        int filasAfectadas = comando.ExecuteNonQuery();
                        if (filasAfectadas == 0)
                        {
                            throw new Exception($"No se encontró la aplicación con ID {aplicacion.Id}");
                        }
                    }
                    catch (SqlException ex)
                    {
                        throw new Exception("Error al actualizar la aplicación en la base de datos", ex);
                    }
                }
            }
        }

        public void Eliminar(int id)
        {
            using (SqlConnection conexion = CreateConnection())
            {
                string query = "DELETE FROM Aplicacion WHERE Id = @Id";

                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@Id", id);

                    try
                    {
                        conexion.Open();
                        int filasAfectadas = comando.ExecuteNonQuery();
                        if (filasAfectadas == 0)
                        {
                            throw new Exception($"No se encontró la aplicación con ID {id}");
                        }
                    }
                    catch (SqlException ex)
                    {
                        throw new Exception("Error al eliminar la aplicación de la base de datos", ex);
                    }
                }
            }
        }

        public Aplicacion ObtenerPorId(int id)
        {
            Aplicacion aplicacion = null;

            using (SqlConnection conexion = CreateConnection())
            {
                string query = @"SELECT Id, Titulo, Descripcion, Desarrolladora, Precio, IdCategoria 
                               FROM Aplicacion WHERE Id = @Id";

                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@Id", id);

                    try
                    {
                        conexion.Open();
                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                aplicacion = new Aplicacion(
                                    (int)reader["Id"],
                                    reader["Titulo"].ToString(),
                                    reader["Descripcion"].ToString(),
                                    reader["Desarrolladora"].ToString(),
                                    (decimal)reader["Precio"],
                                    (int)reader["IdCategoria"]
                                );
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        throw new Exception("Error al obtener la aplicación de la base de datos", ex);
                    }
                }
            }

            return aplicacion;
        }

        public List<Aplicacion> ObtenerTodas()
        {
            List<Aplicacion> aplicaciones = new List<Aplicacion>();

            using (SqlConnection conexion = CreateConnection())
            {
                string query = @"SELECT Id, Titulo, Descripcion, Desarrolladora, Precio, IdCategoria 
                               FROM Aplicacion ORDER BY Titulo";

                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    try
                    {
                        conexion.Open();
                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Aplicacion aplicacion = new Aplicacion(
                                    (int)reader["Id"],
                                    reader["Titulo"].ToString(),
                                    reader["Descripcion"].ToString(),
                                    reader["Desarrolladora"].ToString(),
                                    (decimal)reader["Precio"],
                                    (int)reader["IdCategoria"]
                                );
                                aplicaciones.Add(aplicacion);
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        throw new Exception("Error al obtener las aplicaciones de la base de datos", ex);
                    }
                }
            }

            return aplicaciones;
        }

        public bool Existe(int id)
        {
            using (SqlConnection conexion = CreateConnection())
            {
                string query = "SELECT COUNT(*) FROM Aplicacion WHERE Id = @Id";

                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    comando.Parameters.AddWithValue("@Id", id);

                    try
                    {
                        conexion.Open();
                        int count = (int)comando.ExecuteScalar();
                        return count > 0;
                    }
                    catch (SqlException ex)
                    {
                        throw new Exception("Error al verificar si existe la aplicación", ex);
                    }
                }
            }
        }
    }
}