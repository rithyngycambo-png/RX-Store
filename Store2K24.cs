using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RX_Store
{
    public static class Store2K24
    {
        public static SqlConnection GetConnection()
        {
            string connectionString = "Data Source=MSI; Initial Catalog=dbStore2k25; " +
                "Integrated Security=True";
            SqlConnection connection = new SqlConnection(connectionString);
            return connection;

        }
    }
}
