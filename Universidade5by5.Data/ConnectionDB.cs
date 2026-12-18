using Microsoft.Data.SqlClient;
using System;
using Microsoft.Data.SqlClient;

namespace Universidade5by5.Data
{
    public static class ConnectionDB
    {
        private static string _connectionString =
            "Data Source=localhost\\SQLEXPRESS;" +
            "Database=RafaelCruz;" +
            "Integrated Security=True;" +
            "TrustServerCertificate=True;";

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}