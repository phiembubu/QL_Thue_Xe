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
    public partial class UserControl2_khach_hd : UserControl
    {
        public UserControl2_khach_hd(int idkhach, string hoen, int cccd)
        {
            InitializeComponent();
            label3.Text = idkhach.ToString();  // Lưu IDxe
            label1.Text = hoen;
            label2.Text = cccd.ToString();
        }
    }
}
