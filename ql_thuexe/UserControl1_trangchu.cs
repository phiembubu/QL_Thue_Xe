using System;
using System.Data;
using System.Data.SqlClient;  // Thư viện SQL Server
using System.Windows.Forms;

namespace ql_thuexe
{
    public partial class UserControl1_trangchu : UserControl
    {
        // Chuỗi kết nối SQL Server (cập nhật theo cấu hình của bạn)
        string connectionString = "Data Source=ADMIN-PC\\SQLEXPRESS;Initial Catalog=qlthuexe;Integrated Security=True";

        // Hàm khởi tạo UserControl
        public UserControl1_trangchu()
        {
            InitializeComponent(); // Khởi tạo các thành phần giao diện
        }

        // Hàm để tải dữ liệu từ SQL Server vào DataGridView
        public void LoadData()
        {
            // Tạo kết nối SQL Server
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Truy vấn SQL để lấy dữ liệu
                string query = @"
                    SELECT hopdong.IDhopdong, xe.hinhAnh, xe.bienSo, khach.hoten, hoadon.tongtien, 
                           hopdong.ngaythue, hopdong.ngaytrathuc, hoadon.tinhtrang 
                    FROM xe, khach, hopdong, hoadon 
                    WHERE xe.IDxe = hopdong.IDxe 
                        AND khach.IDkhach = hopdong.IDkhach 
                        AND hopdong.IDhopdong = hoadon.IDhopdong";  // Câu truy vấn lấy thông tin từ các bảng

                // Tạo SqlDataAdapter để thực hiện truy vấn
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);

                // Tạo DataTable để lưu dữ liệu
                DataTable dt = new DataTable();

                // Điền dữ liệu vào DataTable từ kết quả truy vấn
                adapter.Fill(dt);

                // Đưa dữ liệu vào DataGridView
                guna2DataGridView1.DataSource = dt;
            }
        }

        // Sự kiện khi UserControl được tải (Load)
        private void UserControl1_trangchu_Load(object sender, EventArgs e)
        {
            // Gọi hàm LoadData khi UserControl được tải
            LoadData();
        }

        private void guna2PictureBox3_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
