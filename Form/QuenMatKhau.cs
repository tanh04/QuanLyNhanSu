using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyNhanSu
{
    public partial class QuenMatKhau: Form
    {
        public QuenMatKhau()
        {
            InitializeComponent();
            txtKetQua.Text = "";
        }
        Modify modify = new Modify();
        private void btn_LayLai_Click(object sender, EventArgs e)
        {
            string email = txtEmaildky.Text;
            if (email.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập email đăng ký!");
            }
            else
            {
                string query = "Select * From TaiKhoan where Email = '"+email+"'";
                if (modify.TaiKhoans(query).Count != 0)
                {
                    txtKetQua.ForeColor = Color.Blue;
                    txtKetQua.Text = "Mật khẩu: " + modify.TaiKhoans(query)[0].MatKhau;
                }
                else
                {
                    txtKetQua.ForeColor = Color.Red;
                    txtKetQua.Text = "Email này chưa được đăng ký!";
                }
            }
        }
    }
}
