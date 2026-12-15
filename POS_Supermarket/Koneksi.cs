
using System.Data.SqlClient;

namespace POS_Supermarket
{
    public static class Koneksi
    {
        // Connection String SQL Server
        private static readonly string connectionString =
            @"Data Source=.\SQLEXPRESS;
              Initial Catalog=DB_POS_Supermarket;
              Integrated Security=True;";

        // Membuat koneksi database
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
