using System.Configuration;
using System.Data.SqlClient;

namespace Customer_Maintenance
{
    public static class MMABooksDB
    {
        public static SqlConnection GetConnection()
        {
            string connectionString =
                ConfigurationManager.ConnectionStrings["MMABooksConnection"].ConnectionString;

            return new SqlConnection(connectionString);
        }
    }
}