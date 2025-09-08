using System;
using System.Windows.Forms;
using System.Data.SqlClient;  // Sử dụng thư viện SQL Server


namespace ql_thuexe
{
    public partial class manhinhchinh : Form
    {
        // Chuỗi kết nối SQL Server (lưu ý thay đổi theo cấu hình của bạn)
        string connectionString = "Data Source=ADMIN-PC\\SQLEXPRESS;Initial Catalog=qlthuexe;Integrated Security=True";

        public manhinhchinh()
        {
            InitializeComponent();  // Khởi tạo các thành phần giao diện của Form
        }

        // Sự kiện khi Form trang chủ được tải (Load)
        private void manhinhchinh_Load(object sender, EventArgs e)
        {
            // Ẩn tất cả các UserControl khi Form trang chủ tải
            userControl1_trangchu1.Visible = false;
            userControl1_quanlyxe1.Visible = false;
            userControl1_khachthue1.Visible = false;
            userControl1_thuexe1.Visible = false;
            guna2ImageButton1.PerformClick();  // Tự động nhấn nút Trang chủ
        }

        // Sự kiện khi nhấn nút Trang chủ (guna2ImageButton1)
        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {
            // Hiển thị và chuyển đến UserControl Trang chủ
            userControl1_trangchu1.Visible = true;
            userControl1_trangchu1.BringToFront();  // Đưa UserControl Trang chủ ra trước
        }

        // Sự kiện khi nhấn nút Quản lý xe (guna2ImageButton2)
        private void guna2ImageButton2_Click(object sender, EventArgs e)
        {
            // Hiển thị và chuyển đến UserControl Quản lý xe
            userControl1_quanlyxe1.Visible = true;
            userControl1_quanlyxe1.BringToFront();  // Đưa UserControl Quản lý xe ra trước
        }

        // Sự kiện khi nhấn nút Khách thuê (guna2ImageButton3)
        private void guna2ImageButton3_Click(object sender, EventArgs e)
        {
            // Hiển thị và chuyển đến UserControl Khách thuê
            userControl1_khachthue1.Visible = true;
            userControl1_khachthue1.BringToFront();  // Đưa UserControl Khách thuê ra trước
        }

        // Sự kiện khi nhấn nút Thuê xe (guna2ImageButton4)
        private void guna2ImageButton4_Click(object sender, EventArgs e)
        {
            // Hiển thị và chuyển đến UserControl Thuê xe
            userControl1_thuexe1.Visible = true;
            userControl1_thuexe1.BringToFront();  // Đưa UserControl Thuê xe ra trước
        }

        // Sự kiện khi nhấn nút Hóa đơn (guna2ImageButton5)
        private void guna2ImageButton5_Click(object sender, EventArgs e)
        {
            userControl1_hoadon1.Visible = true;
            userControl1_hoadon1.BringToFront();  // Đưa UserControl Hóa đơn ra trước
        }

        // Sự kiện khi nhấn nút Đăng xuất (guna2ImageButton6)
        private void guna2ImageButton6_Click(object sender, EventArgs e)
        {
            // Hiển thị lại Form đăng nhập
            Form_dangnhap formDangNhap = new Form_dangnhap();
            formDangNhap.Show();

            // Đóng Form trang chủ
            this.Close();  // Đóng Form trang chủ (đăng xuất)
        }

        // Phương thức kiểm tra tài khoản người dùng (Ví dụ: Xác thực người dùng từ cơ sở dữ liệu SQL Server)
        private bool AuthenticateUser(string username, string password)
        {
            // Tạo kết nối với SQL Server
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                // Truy vấn SQL để xác thực người dùng
                string query = "SELECT COUNT(1) FROM nguoidung WHERE tendangnhap = @username AND matkhau = @password";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    // Thêm tham số vào truy vấn để tránh SQL Injection
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);

                    // Mở kết nối với cơ sở dữ liệu
                    connection.Open();

                    // Thực thi truy vấn và nhận kết quả
                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    // Nếu có một kết quả trả về thì đăng nhập thành công
                    return count == 1;
                }
            }
        }

    }
}
