using Guna.UI2.WinForms;
using System.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ql_thuexe
{
    public partial class UserControl1_thuexe : UserControl
    {
        // Chuỗi kết nối đến MySQL
        string connectionString = "Data Source=ADMIN-PC\\SQLEXPRESS;Initial Catalog=qlthuexe;Integrated Security=True";

        public UserControl1_thuexe()
        {
            InitializeComponent();
            LoadUserControl2_xe_hop_dong(); // Gọi hàm tải dữ liệu khi khởi tạo
            LoadUserControl2_khach_hd();
            guna2DataGridView1.CellClick += guna2DataGridView1_CellClick;
        }

        // Tải danh sách xe vào FlowLayoutPanel1
        private void LoadUserControl2_xe_hop_dong()
        {
            flowLayoutPanel1.Controls.Clear();  // Xóa các xe cũ trong `FlowLayoutPanel`
            guna2ComboBox3.Items.Clear();
            // Kết nối đến cơ sở dữ liệu và lấy danh sách xe
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM xe";
                SqlCommand cmd = new SqlCommand(query, connection);
                connection.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int idxe = reader.GetInt32(reader.GetOrdinal("IDxe"));
                        string bienSo = reader.GetString(reader.GetOrdinal("bienSo"));
                        int giaThue = reader.GetInt32(reader.GetOrdinal("giaThue"));
                        string hinhAnhPath = reader.GetString(reader.GetOrdinal("hinhAnh"));
                        // Tải ảnh từ đường dẫn
                        try { 
                        Image hinhAnh = Image.FromFile(hinhAnhPath);

                        // Tạo `UserControl2_xe_hop_dong` mới
                        UserControl2_xe_hop_dong item = new UserControl2_xe_hop_dong(idxe, bienSo, giaThue, hinhAnh);

                        // Thêm `UserControl2_xe_hop_dong` vào `FlowLayoutPanel1`
                        flowLayoutPanel1.Controls.Add(item);
                        }
                        catch { }
                        guna2ComboBox3.Items.Add(idxe);
                    }
                }
            }
        }

        // Tải danh sách khách hàng vào FlowLayoutPanel2
        private void LoadUserControl2_khach_hd()
        {
            flowLayoutPanel2.Controls.Clear();  // Xóa các khách hàng cũ trong `FlowLayoutPanel`
            guna2ComboBox2.Items.Clear();
            // Kết nối đến cơ sở dữ liệu và lấy danh sách khách hàng
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM khach";
                SqlCommand cmd = new SqlCommand(query, connection);
                connection.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int idkhach = reader.GetInt32(reader.GetOrdinal("IDkhach"));
                        string hoten = reader.GetString(reader.GetOrdinal("hoten"));
                        int cccd = reader.GetInt32(reader.GetOrdinal("cccd"));

                        // Tạo `UserControl2_khach_hd` mới
                        UserControl2_khach_hd item = new UserControl2_khach_hd(idkhach, hoten, cccd);

                        // Thêm `UserControl2_khach_hd` vào `FlowLayoutPanel2`
                        flowLayoutPanel2.Controls.Add(item);

                        guna2ComboBox2.Items.Add(idkhach);
                    }
                }
            }
        }

        // Sự kiện khi nhấn nút để tải dữ liệu
        private void guna2Button2_Click(object sender, EventArgs e)
        {
            LoadUserControl2_xe_hop_dong();  // Tải danh sách xe
            LoadUserControl2_khach_hd();     // Tải danh sách khách hàng
        }

        // Hàm để tải dữ liệu từ MySQL vào DataGridView
        private void LoadData()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM hopdong";  // Truy vấn lấy tất cả dữ liệu trong bảng xe
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable dt = new DataTable();
                adapter.Fill(dt);  // Điền dữ liệu vào DataTable
                guna2DataGridView1.DataSource = dt;  // Đưa dữ liệu vào DataGridView
            }
        }

        private void UserControl1_thuexe_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // Hàm thêm một hợp đồng mới vào cơ sở dữ liệu
        private void guna2Button3_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (guna2ComboBox1.SelectedItem == null || guna2ComboBox2.SelectedItem == null || guna2ComboBox3.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng điền đầy đủ thông tin về hợp đồng thuê xe!");
                    return;
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();  // Mở kết nối đến cơ sở dữ liệu
                    string query = "INSERT INTO hopdong (IDxe, IDkhach, ngaythue, ngaytradukien, ngaytrathuc, tinhtrang) VALUES (@IDxe, @IDkhach, @ngaythue, @ngaytradukien, @ngaytrathuc, @tinhtrang)";

                    SqlCommand cmd = new SqlCommand(query, connection);  // Tạo câu lệnh SQL

                    cmd.Parameters.AddWithValue("@IDxe", guna2ComboBox3.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@IDkhach", guna2ComboBox2.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@tinhtrang", guna2ComboBox1.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@ngaythue", guna2DateTimePicker3.Value);
                    cmd.Parameters.AddWithValue("@ngaytradukien", guna2DateTimePicker2.Value);
                    cmd.Parameters.AddWithValue("@ngaytrathuc", guna2DateTimePicker1.Value);

                    cmd.ExecuteNonQuery();  // Thực thi câu lệnh SQL
                    MessageBox.Show("Thêm hợp đồng thành công!");  // Thông báo thành công
                    LoadData();  // Tải lại dữ liệu vào DataGridView
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm hợp đồng: " + ex.Message);  // Thông báo lỗi nếu có
            }
        }

        // Hàm cập nhật thông tin hợp đồng trong cơ sở dữ liệu
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (guna2DataGridView1.SelectedRows.Count > 0)
                {
                    int selectedID = Convert.ToInt32(guna2DataGridView1.SelectedRows[0].Cells["IDhopdong"].Value);  // Lấy IDxe từ dòng đã chọn

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();  // Mở kết nối đến cơ sở dữ liệu
                        string query = "UPDATE hopdong SET IDxe = @IDxe, IDkhach = @IDkhach, ngaythue = @ngaythue, ngaytradukien = @ngaytradukien, ngaytrathuc = @ngaytrathuc, tinhtrang = @tinhtrang WHERE IDhopdong = @IDhopdong";
                        SqlCommand cmd = new SqlCommand(query, connection);  // Tạo câu lệnh SQL

                        cmd.Parameters.AddWithValue("@IDhopdong", selectedID);  // Sử dụng IDxe từ dòng đã chọn
                        cmd.Parameters.AddWithValue("@IDxe", guna2ComboBox3.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@IDkhach", guna2ComboBox2.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@tinhtrang", guna2ComboBox1.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@ngaythue", guna2DateTimePicker3.Value);
                        cmd.Parameters.AddWithValue("@ngaytradukien", guna2DateTimePicker2.Value);
                        cmd.Parameters.AddWithValue("@ngaytrathuc", guna2DateTimePicker1.Value);

                        cmd.ExecuteNonQuery();  // Thực thi câu lệnh SQL
                        MessageBox.Show("Cập nhật hợp đồng thành công!");  // Thông báo thành công
                        LoadData();  // Tải lại dữ liệu vào DataGridView
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn hợp đồng cần cập nhật!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật hợp đồng: " + ex.Message);  // Thông báo lỗi nếu có
            }
        }

        // Xử lý sự kiện khi nhấp vào một dòng trong DataGridView
        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = guna2DataGridView1.Rows[e.RowIndex];

                int idxe = Convert.ToInt32(row.Cells["IDxe"].Value);
                int idkhach = Convert.ToInt32(row.Cells["IDkhach"].Value);

                // Kiểm tra xem giá trị có hợp lệ trong ComboBox không
                if (guna2ComboBox3.Items.Contains(idxe))
                {
                    guna2ComboBox3.SelectedItem = idxe;
                }
                if (guna2ComboBox2.Items.Contains(idkhach))
                {
                    guna2ComboBox2.SelectedItem = idkhach;
                }

                guna2ComboBox1.SelectedItem = row.Cells["tinhtrang"].Value.ToString();

                // Cập nhật DateTimePicker
                if (row.Cells["ngaythue"].Value != DBNull.Value)
                {
                    guna2DateTimePicker3.Value = Convert.ToDateTime(row.Cells["ngaythue"].Value);
                }
                if (row.Cells["ngaytradukien"].Value != DBNull.Value)
                {
                    guna2DateTimePicker2.Value = Convert.ToDateTime(row.Cells["ngaytradukien"].Value);
                }
                if (row.Cells["ngaytrathuc"].Value != DBNull.Value)
                {
                    guna2DateTimePicker1.Value = Convert.ToDateTime(row.Cells["ngaytrathuc"].Value);
                }
            }
        }

        // Hàm cập nhật thông tin hợp đồng trong cơ sở dữ liệu
        private void guna2Button4_Click(object sender, EventArgs e)
        {
            try
            {
                if (guna2DataGridView1.SelectedRows.Count > 0)
                {
                    int selectedID = Convert.ToInt32(guna2DataGridView1.SelectedRows[0].Cells["IDhopdong"].Value);  // Lấy IDhopdong từ dòng đã chọn

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();  // Mở kết nối đến cơ sở dữ liệu
                        string query = "DELETE FROM hopdong WHERE IDhopdong = @IDhopdong";
                        SqlCommand cmd = new SqlCommand(query, connection);
                        cmd.Parameters.AddWithValue("@IDhopdong", selectedID);  // Sử dụng IDxe từ dòng đã chọn
                        cmd.ExecuteNonQuery();  // Thực thi câu lệnh SQL
                        MessageBox.Show("Xóa hợp đồng thành công!");  // Thông báo thành công
                        LoadData();  // Tải lại dữ liệu vào DataGridView

                        // Xóa dữ liệu trong các TextBox, ComboBox, PictureBox sau khi xóa thành công
                        guna2ComboBox1.SelectedIndex = -1;
                        guna2ComboBox2.SelectedIndex = -1;
                        guna2DateTimePicker1.Value = DateTime.Now;
                        guna2DateTimePicker2.Value = DateTime.Now;
                        guna2DateTimePicker3.Value = DateTime.Now;
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn một hợp đồng để xóa!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa hợp đồng: " + ex.Message);  // Thông báo lỗi nếu có
            }
        }
    }
}
