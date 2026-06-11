using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace StoreX_Assignment
{
    public static class DatabaseHelper
    {
        private static string connectionString =
            "Data Source=.\\SQLEXPRESS;Initial Catalog=StoreX_Assignment;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=True";
        //private static string connectionString =
        //    "Data Source=.\\SQLEXPRESS;Initial Catalog=StoreX_Assignment;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public static string GetConnectionString()
        {
            return connectionString;
        }
    }
}
