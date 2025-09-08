using System;
using System.Windows.Forms;
using System.Data.SqlClient; // Thư viện cho SQL Server

namespace ql_thuexe
{
    public partial class Form_dangnhap : Form
    {
        // Chuỗi kết nối đến SQL Server
        // Data Source: tên máy chủ SQL Server, Initial Catalog: tên cơ sở dữ liệu, Integrated Security: đăng nhập bằng tài khoản Windows
        string connectionString = "Data Source=ADMIN-PC\\SQLEXPRESS;Initial Catalog=qlthuexe;Integrated Security=True";

        // Truy vấn SQL để kiểm tra thông tin đăng nhập (dùng tham số để tránh SQL Injection)
        string query = "SELECT COUNT(1) FROM nguoidung WHERE tendangnhap = @username AND matkhau = @password";

        public Form_dangnhap()
        {
            InitializeComponent(); // Khởi tạo giao diện Form
        }

        // Xử lý sự kiện khi nhấn vào nút đăng nhập
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            // Lấy dữ liệu từ các TextBox và loại bỏ khoảng trắng
            string username = guna2TextBox1.Text.Trim();
            string password = guna2TextBox2.Text.Trim();

            // Kiểm tra thông tin đăng nhập
            if (AuthenticateUser(username, password))
            {
                // Nếu đăng nhập thành công, mở Form trang chủ và đóng Form đăng nhập hiện tại
                manhinhchinh homeForm = new manhinhchinh();
                homeForm.Show(); // Mở Form trang chủ
                this.Hide(); // Ẩn Form đăng nhập
            }
            else
            {
                // Thông báo lỗi nếu đăng nhập thất bại
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        // Phương thức xác thực thông tin người dùng với cơ sở dữ liệu
        private bool AuthenticateUser(string username, string password)
        {
            // Sử dụng SqlConnection để kết nối với SQL Server
            using (SqlConnection connection = new SqlConnection(connectionString))
            // Sử dụng SqlCommand để thực hiện truy vấn
            using (SqlCommand cmd = new SqlCommand(query, connection))
            {
                // Thêm tham số cho truy vấn để tránh SQL Injection
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                // Mở kết nối và thực hiện truy vấn
                connection.Open();
                int count = Convert.ToInt32(cmd.ExecuteScalar()); // Lấy kết quả đếm số hàng trả về

                // Nếu có đúng một bản ghi khớp (1 kết quả), đăng nhập thành công
                return count == 1;
            }
        }

        // Xử lý sự kiện khi Form đăng nhập tải
        private void Form_dangnhap_Load(object sender, EventArgs e)
        {
            // Kiểm tra nếu chế độ "Nhớ tài khoản" được bật
            if (Properties.Settings.Default.rememberme)
            {
                // Tự động điền thông tin đăng nhập nếu nhớ tài khoản
                guna2TextBox1.Text = Properties.Settings.Default.tendangnhap;
                guna2TextBox2.Text = Properties.Settings.Default.matkhau;
                guna2ToggleSwitch1.Checked = true; // Chuyển trạng thái ToggleSwitch sang bật
            }
            else
            {
                // Để trống thông tin đăng nhập nếu không nhớ tài khoản
                guna2TextBox1.Text = "";
                guna2TextBox2.Text = "";
                guna2ToggleSwitch1.Checked = false;
            }
        }

        // Xử lý sự kiện khi trạng thái của ToggleSwitch "Nhớ tài khoản" thay đổi
        private void guna2ToggleSwitch1_CheckedChanged(object sender, EventArgs e)
        {
            // Lấy lại thông tin đăng nhập từ TextBox
            string username = guna2TextBox1.Text.Trim();
            string password = guna2TextBox2.Text.Trim();

            // Nếu tài khoản hợp lệ, thực hiện lưu hoặc xóa thông tin tài khoản trong cài đặt
            if (AuthenticateUser(username, password))
            {
                if (guna2ToggleSwitch1.Checked)
                {
                    // Nếu bật "Nhớ tài khoản", lưu thông tin vào Settings
                    Properties.Settings.Default.tendangnhap = username;
                    Properties.Settings.Default.matkhau = password;
                    Properties.Settings.Default.rememberme = true;
                }
                else
                {
                    // Nếu tắt "Nhớ tài khoản", xóa thông tin khỏi Settings
                    Properties.Settings.Default.tendangnhap = "";
                    Properties.Settings.Default.matkhau = "";
                    Properties.Settings.Default.rememberme = false;
                }

                // Lưu lại các thay đổi trong Settings
                Properties.Settings.Default.Save();
            }
        }

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
