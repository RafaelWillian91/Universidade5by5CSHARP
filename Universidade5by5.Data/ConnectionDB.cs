using Microsoft.Data.SqlClient;
using System;
using Microsoft.Data.SqlClient;

namespace Universidade5by5.Data
{
    public static class ConnectionDB
    {
        private static string _connectionString =
            "Data Source=SEUIP;" +
            "User ID=interacao;" +
            "Password=SUNHASENHA;" +
            "TrustServerCertificate=True;" +
            "Database=RafaelCruz";

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}