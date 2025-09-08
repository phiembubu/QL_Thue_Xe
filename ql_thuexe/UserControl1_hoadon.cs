using Guna.UI2.WinForms;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace ql_thuexe
{
    public partial class UserControl1_hoadon : UserControl
    {
        // Chuỗi kết nối đến SQL Server
        string connectionString = "Data Source=ADMIN-PC\\SQLEXPRESS;Initial Catalog=qlthuexe;Integrated Security=True";
        string query = "SELECT * FROM hoadon";

        public UserControl1_hoadon()
        {
            InitializeComponent();
            LoadHopDongData();
            LoadData();
        }

        // Hàm tải dữ liệu từ bảng hopdong vào ComboBox
        public void LoadHopDongData()
        {
            guna2ComboBox1.Items.Clear(); // Xóa các mục cũ trong ComboBox

            // Tạo kết nối đến cơ sở dữ liệu SQL Server
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    // Câu truy vấn SQL để lấy tất cả IDhopdong từ bảng hopdong
                    string query = "SELECT IDhopdong FROM hopdong";

                    // Tạo đối tượng SqlCommand
                    SqlCommand cmd = new SqlCommand(query, connection);

                    // Mở kết nối đến cơ sở dữ liệu
                    connection.Open();

                    // Thực thi câu lệnh SQL và lấy kết quả
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        // Đọc từng dòng trong kết quả truy vấn
                        while (reader.Read())
                        {
                            // Lấy giá trị IDhopdong từ mỗi dòng
                            int idhopdong = reader.GetInt32(0);

                            // Thêm IDhopdong vào ComboBox
                            guna2ComboBox1.Items.Add(idhopdong);
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Hiển thị thông báo lỗi nếu có vấn đề khi truy cập cơ sở dữ liệu
                    MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message);
                }
            }
        }

        // Hàm để tải dữ liệu từ SQL Server vào DataGridView
        private void LoadData()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
            {
                DataTable dt = new DataTable();
                adapter.Fill(dt);  // Điền dữ liệu vào DataTable
                guna2DataGridView1.DataSource = dt;  // Đưa dữ liệu vào DataGridView
            }
        }

        // Hàm thêm một hoá đơn mới vào cơ sở dữ liệu
        private void guna2Button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (guna2ComboBox1.SelectedItem == null || guna2ComboBox2.SelectedItem == null || guna2TextBox1.Text == null)
                {
                    MessageBox.Show("Vui lòng điền đầy đủ thông tin về hoá đơn thanh toán thuê xe!");
                    return;
                }

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();  // Mở kết nối đến cơ sở dữ liệu
                    string query = "INSERT INTO hoadon (IDhopdong, ngaylap, tongtien, tinhtrang) VALUES (@IDhopdong, @ngaylap, @tongtien, @tinhtrang)";

                    SqlCommand cmd = new SqlCommand(query, connection);  // Tạo câu lệnh SQL

                    cmd.Parameters.AddWithValue("@IDhopdong", Convert.ToInt32(guna2ComboBox1.SelectedItem));
                    cmd.Parameters.AddWithValue("@tinhtrang", guna2ComboBox2.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@ngaylap", guna2DateTimePicker3.Value);
                    cmd.Parameters.AddWithValue("@tongtien", guna2TextBox1.Text);

                    cmd.ExecuteNonQuery();  // Thực thi câu lệnh SQL
                    MessageBox.Show("Thêm hoá đơn thành công!");  // Thông báo thành công
                    LoadData();  // Tải lại dữ liệu vào DataGridView
                    LoadHopDongData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm hoá đơn: " + ex.Message);  // Thông báo lỗi nếu có
            }
        }

        // Hàm xử lý khi click vào một dòng trong DataGridView để hiển thị thông tin lên các điều khiển
        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra xem có hàng nào được chọn hay không
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = guna2DataGridView1.Rows[e.RowIndex];

                // Kiểm tra và gán giá trị IDhopdong từ DataGridView vào ComboBox1
                int idhopdong = Convert.ToInt32(row.Cells["IDhopdong"].Value);
                guna2ComboBox1.SelectedIndex = guna2ComboBox1.Items.IndexOf(idhopdong);

                // Kiểm tra và gán giá trị tình trạng từ DataGridView vào ComboBox2
                string tinhtrang = row.Cells["tinhtrang"].Value.ToString();
                guna2ComboBox2.SelectedIndex = guna2ComboBox2.Items.IndexOf(tinhtrang);

                // Gán giá trị tổng tiền vào TextBox1
                guna2TextBox1.Text = row.Cells["tongtien"].Value.ToString();

                // Gán giá trị cho DateTimePicker (giả sử cột "ngaylap" chứa dữ liệu ngày)
                if (row.Cells["ngaylap"].Value != DBNull.Value)
                {
                    guna2DateTimePicker3.Value = Convert.ToDateTime(row.Cells["ngaylap"].Value);
                }
            }
        }

        // Hàm cập nhật thông tin hoá đơn trong cơ sở dữ liệu
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (guna2DataGridView1.SelectedRows.Count > 0)
                {
                    int selectedID = Convert.ToInt32(guna2DataGridView1.SelectedRows[0].Cells["IDhoadon"].Value);

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        string query = "UPDATE hoadon SET IDhopdong = @IDhopdong, ngaylap = @ngaylap, tongtien = @tongtien, tinhtrang = @tinhtrang WHERE IDhoadon = @IDhoadon";
                        SqlCommand cmd = new SqlCommand(query, connection);

                        cmd.Parameters.AddWithValue("@IDhoadon", selectedID);
                        cmd.Parameters.AddWithValue("@IDhopdong", guna2ComboBox1.SelectedItem);
                        cmd.Parameters.AddWithValue("@tinhtrang", guna2ComboBox2.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@ngaylap", guna2DateTimePicker3.Value);
                        cmd.Parameters.AddWithValue("@tongtien", guna2TextBox1.Text);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Cập nhật hoá đơn thành công!");
                        LoadData();
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn một hoá đơn để cập nhật!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật hoá đơn: " + ex.Message);
            }
        }

        // Hàm xóa một hoá đơn khỏi cơ sở dữ liệu
        private void guna2Button4_Click(object sender, EventArgs e)
        {
            try
            {
                if (guna2DataGridView1.SelectedRows.Count > 0)
                {
                    int selectedID = Convert.ToInt32(guna2DataGridView1.SelectedRows[0].Cells["IDhoadon"].Value);

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        string query = "DELETE FROM hoadon WHERE IDhoadon = @IDhoadon";
                        SqlCommand cmd = new SqlCommand(query, connection);
                        cmd.Parameters.AddWithValue("@IDhoadon", selectedID);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Xóa hoá đơn thành công!");
                        LoadData();

                        // Xóa dữ liệu trong các TextBox, ComboBox, PictureBox sau khi xóa thành công
                        guna2ComboBox1.SelectedIndex = -1;
                        guna2ComboBox2.SelectedIndex = -1;
                        guna2DateTimePicker3.Value = DateTime.Now;
                        guna2TextBox1.Text = string.Empty;
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn một hoá đơn để xóa!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa hoá đơn: " + ex.Message);
            }
        }

        private void guna2ComboBox1_Click(object sender, EventArgs e)
        {
            LoadHopDongData();
        }
    }
}
