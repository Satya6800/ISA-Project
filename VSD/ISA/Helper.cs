using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISA
{
    internal class Helper
    {
        private readonly string connectionString = "Server=SATYAOFFICIAL\\SQLEXPRESS;Database=S;Trusted_Connection=True;TrustServerCertificate=True;";

        SqlConnection con;

        public void Connection()
        {
            //SqlDependency.Stop(con);s
        }
    }
}
