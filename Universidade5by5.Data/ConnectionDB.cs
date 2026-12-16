using Microsoft.Data.SqlClient;
using System;
using Microsoft.Data.SqlClient;

namespace Universidade5by5.Data
{
    public static class ConnectionDB
    {
        private static string _connectionString =
            "Data Source=179.108.107.183;" +
            "User ID=interacao;" +
            "Password=;" +
            "TrustServerCertificate=True;" +
            "Database=RafaelCruz";

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}