using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ql_thuexe
{

    public partial class Form2: Form
    {
        string connectionString = "Data Source=ADMIN-PC\\SQLEXPRESS;Initial Catalog=qlthuexe;Integrated Security=True";
        DataTable dt = new DataTable(); 
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                try
                {
                    string query = "SELECT * FROM xe ";
                    // Sử dụng SqlDataAdapter để thực thi câu lệnh SQL và điền dữ liệu vào DataTable
                    using (SqlDataAdapter dataAdapter = new SqlDataAdapter(query, connection))
                    {
                        dataAdapter.Fill(dt);
                    }
                }
                catch (Exception ex) { MessageBox.Show("Thông tin trong"); }
            }
            CrystalReport1 rp = new CrystalReport1();
            rp.SetDataSource(dt);
            crystalReportViewer1.ReportSource = rp;
        }
    }
}
