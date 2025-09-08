using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ql_thuexe
{
    public partial class Form_tonghop : Form
    {
        string connectionString = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=qlthuexe;Integrated Security=True;";
        DataTable dt = new DataTable();

        public Form_tonghop()
        {
            InitializeComponent();
        }

        private void Form_tonghop_Load(object sender, EventArgs e)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Create the command and set the stored procedure
                using (SqlCommand cmd = new SqlCommand("laydulieutrangchu", connection))
                {
                    cmd.CommandType = CommandType.StoredProcedure; // Indicate that it's a stored procedure

                    // Execute the command using SqlDataAdapter
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                    dataAdapter.Fill(dt); // Fill the DataTable with data
                }
            }

            // Set the data source for the report viewer
            rpt_tonghop rp = new rpt_tonghop();
            rp.SetDataSource(dt);
            crystalReportViewer1.ReportSource = rp;
        }

    }
}
