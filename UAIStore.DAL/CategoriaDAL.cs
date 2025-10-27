using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using UAIStore.Entity;

namespace UAIStore.DAL
{
    public class CategoriaDAL : BaseDAL
    {
        public List<Categoria> ObtenerTodas()
        {
            List<Categoria> categorias = new List<Categoria>();

            using (SqlConnection conexion = CreateConnection())
            {
                string query = "SELECT Id, Descripcion FROM Categoria ORDER BY Descripcion";

                using (SqlCommand comando = new SqlCommand(query, conexion))
                {
                    try
                    {
                        conexion.Open();
                        using (SqlDataReader reader = comando.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Categoria categoria = new Categoria(
                                    (int)reader["Id"],
                                    reader["Descripcion"].ToString()
                                );
                                categorias.Add(categoria);
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        throw new Exception("Error al obtener las categorías de la base de datos", ex);
                    }
                }
            }

            return categorias;
        }

        public Categoria ObtenerPorId(int id)
        {
            Categoria categoria = null;

            using (SqlConnection conexion = CreateConnection())
            {
                string query = "SELECT Id, Descripcion FROM Categoria WHERE Id = @Id";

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
                                categoria = new Categoria(
                                    (int)reader["Id"],
                                    reader["Descripcion"].ToString()
                                );
                            }
                        }
                    }
                    catch (SqlException ex)
                    {
                        throw new Exception("Error al obtener la categoría de la base de datos", ex);
                    }
                }
            }

            return categoria;
        }

        public bool Existe(int id)
        {
            using (SqlConnection conexion = CreateConnection())
            {
                string query = "SELECT COUNT(*) FROM Categoria WHERE Id = @Id";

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
                        throw new Exception("Error al verificar si existe la categoría", ex);
                    }
                }
            }
        }
    }
}