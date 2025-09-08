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
    public partial class Form_bcdsxe : Form
    {
        string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=qlthuexe;Integrated Security=True;";
        DataTable dt = new DataTable();
        public Form_bcdsxe()
        {
            InitializeComponent();
        }

        private void Form_bcdsxe_Load(object sender, EventArgs e)
        {
            
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM xe";
                // Sử dụng SqlDataAdapter để thực thi câu lệnh SQL và điền dữ liệu vào DataTable
                using (SqlDataAdapter dataAdapter = new SqlDataAdapter(query, connection))
                {
                    dataAdapter.Fill(dt);
                }
            }
            rpt_xe rp = new rpt_xe();
            rp.SetDataSource(dt);
            crystalReportViewer1.ReportSource = rp;
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            if(guna2TextBox3.Text == "")
            {
                MessageBox.Show("Vui lòng điền mã sinh viên cần xem!");
            }
            else
            {
                dt.Clear();
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM xe where IDxe = '"+guna2TextBox3.Text+"'";
                    // Sử dụng SqlDataAdapter để thực thi câu lệnh SQL và điền dữ liệu vào DataTable
                    using (SqlDataAdapter dataAdapter = new SqlDataAdapter(query, connection))
                    {
                        dataAdapter.Fill(dt);
                    }
                }
                rpt_xe rp = new rpt_xe();
                rp.SetDataSource(dt);
                crystalReportViewer1.ReportSource = rp;
            }
        }
    }
}
