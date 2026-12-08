using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace SMS.Util
{
    public class DBConnection
    {
        public static SqlConnection GetConnection()
        {
            string connectionString = PropertyUtil.GetConnectionString();
            return new SqlConnection(connectionString);
        }
    }
}
