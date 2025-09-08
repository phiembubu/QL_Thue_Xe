using System;
using System.Data;
using System.Data.SqlClient;  // Thêm thư viện SqlClient để kết nối với SQL Server
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Guna.UI2.WinForms;

namespace ql_thuexe
{
    public partial class UserControl1_khachthue : UserControl
    {
        // Chuỗi kết nối đến SQL Server
        string connectionString = "Data Source=ADMIN-PC\\SQLEXPRESS;Initial Catalog=qlthuexe;Integrated Security=True";
        private string selectedImagePath = string.Empty;

        public UserControl1_khachthue()
        {
            InitializeComponent();
            guna2DataGridView1.CellClick += guna2DataGridView1_CellClick;
        }

        // Hàm để duyệt và chọn ảnh từ bộ nhớ máy tính
        private void guna2Button2_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                openFileDialog.Title = "Chọn ảnh cho xe";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    guna2PictureBox1.Image = Image.FromFile(openFileDialog.FileName);
                    guna2PictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                    selectedImagePath = openFileDialog.FileName; // Lưu đường dẫn ảnh
                }
            }
        }

        // Hàm để tải dữ liệu từ SQL Server vào DataGridView
        private void LoadData()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))  // Sử dụng SqlConnection thay cho MySqlConnection
            {
                string query = "SELECT * FROM khach";  // Truy vấn lấy tất cả dữ liệu trong bảng khach
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);  // Sử dụng SqlDataAdapter
                DataTable dt = new DataTable();
                adapter.Fill(dt);  // Điền dữ liệu vào DataTable
                guna2DataGridView1.DataSource = dt;  // Đưa dữ liệu vào DataGridView
            }
        }

        private void UserControl1_khachthue_Load(object sender, EventArgs e)
        {
            LoadData();  // Tải dữ liệu khi UserControl được tải
        }

        // Hàm thêm một khách mới vào cơ sở dữ liệu
        private void guna2Button3_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra giá trị số điện thoại hợp lệ
                int sodienthoai;
                if (!int.TryParse(guna2TextBox4.Text, out sodienthoai))
                {
                    MessageBox.Show("Số điện thoại không hợp lệ. Vui lòng nhập một số hợp lệ.");
                    return;  // Dừng thực thi nếu số điện thoại không hợp lệ
                }

                // Kiểm tra giá trị CMMND/CCCD hợp lệ
                int cccd;
                if (!int.TryParse(guna2TextBox1.Text, out cccd))
                {
                    MessageBox.Show("CCCD không hợp lệ. Vui lòng nhập một số hợp lệ.");
                    return;  // Dừng thực thi nếu CCCD không hợp lệ
                }

                if (string.IsNullOrWhiteSpace(guna2TextBox1.Text) || string.IsNullOrWhiteSpace(guna2TextBox2.Text) || guna2TextBox3.Text == null || guna2TextBox4.Text == null)
                {
                    MessageBox.Show("Vui lòng điền đầy đủ thông tin về biển số xe, hãng xe, loại xe và tình trạng.");
                    return;
                }

                using (SqlConnection connection = new SqlConnection(connectionString))  // Sử dụng SqlConnection thay cho MySqlConnection
                {
                    connection.Open();  // Mở kết nối đến cơ sở dữ liệu
                    string query = "INSERT INTO khach (hoten, cccd, diachi, hinhanh, sdt) VALUES (@hoten, @cccd, @diachi, @hinhanh, @sdt)";

                    SqlCommand cmd = new SqlCommand(query, connection);  // Tạo câu lệnh SQL

                    cmd.Parameters.AddWithValue("@hoten", guna2TextBox3.Text);
                    cmd.Parameters.AddWithValue("@cccd", cccd);
                    cmd.Parameters.AddWithValue("@diachi", guna2TextBox2.Text);
                    cmd.Parameters.AddWithValue("@sdt", sodienthoai);
                    cmd.Parameters.AddWithValue("@hinhanh", selectedImagePath);  // Lưu đường dẫn ảnh

                    cmd.ExecuteNonQuery();  // Thực thi câu lệnh SQL
                    MessageBox.Show("Thêm khách thành công!");  // Thông báo thành công
                    LoadData();  // Tải lại dữ liệu vào DataGridView
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm khách: " + ex.Message);  // Thông báo lỗi nếu có
            }
        }


        // Hàm xử lý khi click vào một dòng trong DataGridView để hiển thị thông tin lên các điều khiển
        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra xem có hàng nào được chọn hay không
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = guna2DataGridView1.Rows[e.RowIndex];

                // Hiển thị dữ liệu lên các TextBox và ComboBox
                guna2TextBox1.Text = row.Cells["cccd"].Value.ToString();
                guna2TextBox2.Text = row.Cells["diachi"].Value.ToString();
                guna2TextBox3.Text = row.Cells["hoten"].Value.ToString();
                guna2TextBox4.Text = row.Cells["sdt"].Value.ToString();

                // Kiểm tra nếu có đường dẫn ảnh và hiển thị ảnh lên PictureBox
                string imagePath = row.Cells["hinhAnh"].Value.ToString();
                if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
                {
                    guna2PictureBox1.Image = Image.FromFile(imagePath);
                    guna2PictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                }
                else
                {
                    guna2PictureBox1.Image = null;
                }
            }
        }

        // Hàm cập nhật thông tin khách trong cơ sở dữ liệu
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (guna2DataGridView1.SelectedRows.Count > 0)
                {
                    int selectedID = Convert.ToInt32(guna2DataGridView1.SelectedRows[0].Cells["IDkhach"].Value);  // Lấy IDkhach từ dòng đã chọn

                    // Kiểm tra giá trị số điện thoại hợp lệ
                    int sodienthoai;
                    if (!int.TryParse(guna2TextBox4.Text, out sodienthoai))
                    {
                        MessageBox.Show("Số điện thoại không hợp lệ. Vui lòng nhập một số hợp lệ.");
                        return;  // Dừng thực thi nếu số điện thoại không hợp lệ
                    }

                    // Kiểm tra giá trị CMMND/CCCD hợp lệ
                    int cccd;
                    if (!int.TryParse(guna2TextBox1.Text, out cccd))
                    {
                        MessageBox.Show("CCCD không hợp lệ. Vui lòng nhập một số hợp lệ.");
                        return;  // Dừng thực thi nếu CCCD không hợp lệ
                    }

                    using (SqlConnection connection = new SqlConnection(connectionString))  // Sử dụng SqlConnection thay cho MySqlConnection
                    {
                        connection.Open();  // Mở kết nối đến cơ sở dữ liệu
                        string query = "UPDATE khach SET hoten = @hoten, cccd = @cccd, diachi = @diachi, hinhanh = @hinhanh, sdt = @sdt WHERE IDkhach = @IDkhach";
                        SqlCommand cmd = new SqlCommand(query, connection);  // Tạo câu lệnh SQL

                        cmd.Parameters.AddWithValue("@IDkhach", selectedID);  // Sử dụng IDkhach từ dòng đã chọn
                        cmd.Parameters.AddWithValue("@hoten", guna2TextBox3.Text);
                        cmd.Parameters.AddWithValue("@cccd", cccd);
                        cmd.Parameters.AddWithValue("@diachi", guna2TextBox2.Text);
                        cmd.Parameters.AddWithValue("@sdt", sodienthoai);
                        cmd.Parameters.AddWithValue("@hinhAnh", selectedImagePath);  // Lưu đường dẫn ảnh

                        cmd.ExecuteNonQuery();  // Thực thi câu lệnh SQL
                        MessageBox.Show("Cập nhật thông tin khách thành công!");  // Thông báo thành công
                        LoadData();  // Tải lại dữ liệu vào DataGridView
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn một khách thuê để cập nhật!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật khách thuê: " + ex.Message);  // Thông báo lỗi nếu có
            }
        }

        // Hàm xoá thông tin khách thuê trong cơ sở dữ liệu
        private void guna2Button4_Click(object sender, EventArgs e)
        {
            try
            {
                if (guna2DataGridView1.SelectedRows.Count > 0)
                {
                    int selectedID = Convert.ToInt32(guna2DataGridView1.SelectedRows[0].Cells["IDkhach"].Value);  // Lấy IDxe từ dòng đã chọn

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();  // Mở kết nối đến cơ sở dữ liệu
                        string query = "DELETE FROM khach WHERE IDkhach = @IDkhach";
                        SqlCommand cmd = new SqlCommand(query, connection);
                        cmd.Parameters.AddWithValue("@IDkhach", selectedID);  // Sử dụng IDxe từ dòng đã chọn
                        cmd.ExecuteNonQuery();  // Thực thi câu lệnh SQL
                        MessageBox.Show("Xóa khách thuê thành công!");  // Thông báo thành công
                        LoadData();  // Tải lại dữ liệu vào DataGridView

                        // Xóa dữ liệu trong các TextBox, ComboBox, PictureBox sau khi xóa thành công
                        guna2TextBox1.Text = string.Empty;
                        guna2TextBox2.Text = string.Empty;
                        guna2TextBox3.Text = string.Empty;
                        guna2TextBox4.Text = string.Empty;
                        guna2PictureBox1.Image = null;
                        selectedImagePath = string.Empty; // Reset đường dẫn ảnh đã chọn
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn một thông tin khách thuê để xóa!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa khách thuê: " + ex.Message);  // Thông báo lỗi nếu có
            }
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            
        }
    }
}
