using System;
using System.Configuration;
using System.Data.SqlClient;

namespace DataManagement
{
    public class ConnectionBuilder
    {
        private static string GetConnectionString(string name)
        {
            return ConfigurationManager.ConnectionStrings[name].ConnectionString;
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(GetConnectionString("Default"));
        }
    }

}
