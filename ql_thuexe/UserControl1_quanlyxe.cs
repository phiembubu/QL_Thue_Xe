using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Data.SqlClient;  // Sử dụng thư viện SQL Server

namespace ql_thuexe
{
    public partial class UserControl1_quanlyxe : UserControl
    {
        // Chuỗi kết nối đến SQL Server (cập nhật theo cấu hình của bạn)
        string connectionString = "Data Source=ADMIN-PC\\SQLEXPRESS;Initial Catalog=qlthuexe;Integrated Security=True";
        private string selectedImagePath = string.Empty;

        public UserControl1_quanlyxe()
        {
            InitializeComponent();
            guna2DataGridView1.CellClick += guna2DataGridView1_CellClick;  // Xử lý sự kiện click vào DataGridView
        }

        // Hàm để duyệt và chọn ảnh từ bộ nhớ máy tính
        private void guna2Button2_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";  // Chỉ cho phép chọn các file ảnh
                openFileDialog.Title = "Chọn ảnh cho xe";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    guna2PictureBox1.Image = Image.FromFile(openFileDialog.FileName);  // Hiển thị ảnh lên PictureBox
                    guna2PictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                    selectedImagePath = openFileDialog.FileName;  // Lưu đường dẫn ảnh
                }
            }
        }

        // Hàm để tải dữ liệu từ SQL Server vào DataGridView
        private void LoadData()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM xe";  // Truy vấn lấy tất cả dữ liệu trong bảng xe
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dt = new DataTable();
                adapter.Fill(dt);  // Điền dữ liệu vào DataTable
                guna2DataGridView1.DataSource = dt;  // Đưa dữ liệu vào DataGridView
            }
        }

        private void UserControl1_quanlyxe_Load(object sender, EventArgs e)
        {
            LoadData();  // Tải dữ liệu khi UserControl được tải
        }

        // Hàm thêm một xe mới vào cơ sở dữ liệu
        private void guna2Button3_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra giá trị giá thuê hợp lệ
                int giathue;
                if (!int.TryParse(guna2TextBox3.Text, out giathue))
                {
                    MessageBox.Show("Giá thuê không hợp lệ. Vui lòng nhập một số hợp lệ.");
                    return;  // Dừng thực thi nếu giá thuê không hợp lệ
                }

                if (string.IsNullOrWhiteSpace(guna2TextBox1.Text) || string.IsNullOrWhiteSpace(guna2TextBox2.Text) || guna2ComboBox1.SelectedItem == null || guna2ComboBox2.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng điền đầy đủ thông tin về biển số xe, hãng xe, loại xe và tình trạng.");
                    return;
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();  // Mở kết nối đến cơ sở dữ liệu
                    string query = "INSERT INTO xe (bienSo, loaiXe, hangXe, hinhAnh, giaThue, tinhTrang) VALUES (@bienSo, @loaiXe, @hangXe, @hinhAnh, @giaThue, @tinhTrang)";

                    SqlCommand cmd = new SqlCommand(query, connection);  // Tạo câu lệnh SQL

                    cmd.Parameters.AddWithValue("@bienSo", guna2TextBox1.Text);
                    cmd.Parameters.AddWithValue("@hangXe", guna2TextBox2.Text);
                    cmd.Parameters.AddWithValue("@loaiXe", guna2ComboBox1.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@tinhTrang", guna2ComboBox2.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@giaThue", giathue);  // Lưu giá thuê đã kiểm tra hợp lệ
                    cmd.Parameters.AddWithValue("@hinhAnh", selectedImagePath);  // Lưu đường dẫn ảnh

                    cmd.ExecuteNonQuery();  // Thực thi câu lệnh SQL
                    MessageBox.Show("Thêm xe thành công!");  // Thông báo thành công
                    LoadData();  // Tải lại dữ liệu vào DataGridView
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm xe: " + ex.Message);  // Thông báo lỗi nếu có
            }
        }

        // Hàm cập nhật thông tin xe trong cơ sở dữ liệu
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (guna2DataGridView1.SelectedRows.Count > 0)
                {
                    int selectedID = Convert.ToInt32(guna2DataGridView1.SelectedRows[0].Cells["IDxe"].Value);  // Lấy IDxe từ dòng đã chọn

                    // Kiểm tra giá trị giá thuê hợp lệ
                    int giathue;
                    if (!int.TryParse(guna2TextBox3.Text, out giathue))
                    {
                        MessageBox.Show("Giá thuê không hợp lệ. Vui lòng nhập một số hợp lệ.");
                        return;
                    }

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();  // Mở kết nối đến cơ sở dữ liệu
                        string query = "UPDATE xe SET bienSo = @bienSo, hangXe = @hangXe, loaiXe = @loaiXe, tinhTrang = @tinhTrang, giaThue = @giaThue, hinhAnh = @hinhAnh WHERE IDxe = @IDxe";
                        SqlCommand cmd = new SqlCommand(query, connection);  // Tạo câu lệnh SQL

                        cmd.Parameters.AddWithValue("@IDxe", selectedID);  // Sử dụng IDxe từ dòng đã chọn
                        cmd.Parameters.AddWithValue("@bienSo", guna2TextBox1.Text);
                        cmd.Parameters.AddWithValue("@hangXe", guna2TextBox2.Text);
                        cmd.Parameters.AddWithValue("@loaiXe", guna2ComboBox1.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@tinhTrang", guna2ComboBox2.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@giaThue", giathue);  // Lưu giá thuê đã kiểm tra hợp lệ
                        cmd.Parameters.AddWithValue("@hinhAnh", selectedImagePath);  // Lưu đường dẫn ảnh

                        cmd.ExecuteNonQuery();  // Thực thi câu lệnh SQL
                        MessageBox.Show("Cập nhật xe thành công!");  // Thông báo thành công
                        LoadData();  // Tải lại dữ liệu vào DataGridView
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn một xe để cập nhật!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật xe: " + ex.Message);  // Thông báo lỗi nếu có
            }
        }

        // Hàm xóa một xe khỏi cơ sở dữ liệu
        private void guna2Button4_Click(object sender, EventArgs e)
        {
            try
            {
                if (guna2DataGridView1.SelectedRows.Count > 0)
                {
                    int selectedID = Convert.ToInt32(guna2DataGridView1.SelectedRows[0].Cells["IDxe"].Value);  // Lấy IDxe từ dòng đã chọn

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();  // Mở kết nối đến cơ sở dữ liệu
                        string query = "DELETE FROM xe WHERE IDxe = @IDxe";
                        SqlCommand cmd = new SqlCommand(query, connection);
                        cmd.Parameters.AddWithValue("@IDxe", selectedID);  // Sử dụng IDxe từ dòng đã chọn
                        cmd.ExecuteNonQuery();  // Thực thi câu lệnh SQL
                        MessageBox.Show("Xóa xe thành công!");  // Thông báo thành công
                        LoadData();  // Tải lại dữ liệu vào DataGridView

                        // Xóa dữ liệu trong các TextBox, ComboBox, PictureBox sau khi xóa thành công
                        guna2TextBox1.Text = string.Empty;
                        guna2TextBox2.Text = string.Empty;
                        guna2TextBox3.Text = string.Empty;
                        guna2ComboBox1.SelectedIndex = -1;
                        guna2ComboBox2.SelectedIndex = -1;
                        guna2PictureBox1.Image = null;
                        selectedImagePath = string.Empty; // Reset đường dẫn ảnh đã chọn
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn một xe để xóa!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa xe: " + ex.Message);  // Thông báo lỗi nếu có
            }
        }

        // Hàm xử lý khi click vào một dòng trong DataGridView để hiển thị thông tin lên các điều khiển
        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = guna2DataGridView1.Rows[e.RowIndex];

                guna2TextBox1.Text = row.Cells["bienSo"].Value.ToString();  // Hiển thị biển số xe
                guna2TextBox2.Text = row.Cells["hangXe"].Value.ToString();  // Hiển thị hãng xe
                guna2ComboBox1.SelectedItem = row.Cells["loaiXe"].Value.ToString();  // Hiển thị loại xe
                guna2ComboBox2.SelectedItem = row.Cells["tinhTrang"].Value.ToString();  // Hiển thị tình trạng xe
                guna2TextBox3.Text = row.Cells["giaThue"].Value.ToString();  // Hiển thị giá thuê

                if (row.Cells["hinhAnh"].Value != DBNull.Value)
                {
                    string imagePath = row.Cells["hinhAnh"].Value.ToString();  // Lấy đường dẫn ảnh
                    if (File.Exists(imagePath))  // Kiểm tra ảnh có tồn tại không
                    {
                        guna2PictureBox1.Image = Image.FromFile(imagePath);  // Hiển thị ảnh lên PictureBox
                    }
                }
            }
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
        }
    }
}
