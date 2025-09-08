using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ql_thuexe
{
    public partial class UserControl2_xe_hop_dong : UserControl
    {
        public UserControl2_xe_hop_dong(int idxe, string bienSo, int giaThue, Image hinhAnh)
        {
            InitializeComponent();
            label4.Text = idxe.ToString();  // Lưu IDxe
            label1.Text = bienSo;
            label2.Text = giaThue.ToString();
            guna2PictureBox1.Image = hinhAnh;
            guna2PictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
        }

    }
}
