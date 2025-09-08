using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ql_thuexe
{
    public partial class Form3 : Form
    {
        string connectionString = "Data Source=ADMIN-PC\\SQLEXPRESS;Initial Catalog=qlthuexe;Integrated Security=True";
        DataTable dt = new DataTable();
        public Form3()
        {
            InitializeComponent();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            dt.Clear();
            crystalReportViewer1.ReportSource = null;
            crystalReportViewer1.Refresh();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                try
                {
                    string query = "select * from [dbo].[khach] where [IDkhach] = " + guna2TextBox1.Text;
                    // Sử dụng SqlDataAdapter để thực thi câu lệnh SQL và điền dữ liệu vào DataTable
                    using (SqlDataAdapter dataAdapter = new SqlDataAdapter(query, connection))
                    {
                        dataAdapter.Fill(dt);
                    }
                }
                catch (Exception ex) { MessageBox.Show("Thông tin trong"); }
            }
            CrystalReport3 rp = new CrystalReport3();
            rp.SetDataSource(dt);
            crystalReportViewer1.ReportSource = rp;
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                try
                {
                    string query = "select * from [dbo].[khach] ";
                    // Sử dụng SqlDataAdapter để thực thi câu lệnh SQL và điền dữ liệu vào DataTable
                    using (SqlDataAdapter dataAdapter = new SqlDataAdapter(query, connection))
                    {
                        dataAdapter.Fill(dt);
                    }
                }
                catch (Exception ex) { MessageBox.Show("Thông tin trong"); }
            }
            CrystalReport3 rp = new CrystalReport3();
            rp.SetDataSource(dt);
            crystalReportViewer1.ReportSource = rp;
        }
    }
}
