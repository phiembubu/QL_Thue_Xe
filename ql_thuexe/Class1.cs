using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ql_thuexe
{
    class Class1
    {
        public static SqlConnection ket_noi1 = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=qlthuexe;Integrated Security=True;");     
        public string ket_noi()
        {
            string conn = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=qlthuexe;Integrated Security=True;";
            return conn;
        }
    }
}
