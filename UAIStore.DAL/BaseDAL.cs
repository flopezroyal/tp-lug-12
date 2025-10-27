using System;
using System.Configuration;
using System.Data.SqlClient;

namespace UAIStore.DAL
{
    public abstract class BaseDAL
    {
        protected string ConnectionString { get; private set; }

        protected BaseDAL()
        {
            try
            {
                ConnectionString = ConfigurationManager.ConnectionStrings["UAIStore"]?.ConnectionString;
                if (string.IsNullOrEmpty(ConnectionString))
                {
                    throw new InvalidOperationException("No se encontró la cadena de conexión 'UAIStore' en el archivo de configuración.");
                }
            }
            catch (ConfigurationErrorsException ex)
            {
                throw new InvalidOperationException("Error al leer la configuración: " + ex.Message, ex);
            }
        }

        protected SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}