using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CampusOneAcademyProject
{
    public class DatabaseConnection
        {
        public static SqlConnection GetConnection()
            {
            return new SqlConnection(
                @"Data Source=Dell\SQLEXPRESS;Initial Catalog=Student;Integrated Security=True");
            }
        }
    
}

