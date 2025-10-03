using MySql.Data.MySqlClient;

namespace WebApplication1.ModeloDAO
{
    public class ConexionDB
    {
        private static string _connectionString = "server=localhost;port=3306;database=db_entidades;user=root;password=;CharSet=utf8mb4;SslMode=None;";

        public static MySqlConnection ObtenerConexion()
        {
            return new MySqlConnection(_connectionString);
        }
    }
}