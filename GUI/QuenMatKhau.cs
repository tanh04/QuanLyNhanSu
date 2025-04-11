using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyNhanSu
{
    public partial class QuenMatKhau : Form
    {
        public QuenMatKhau()
        {
            InitializeComponent();
            this.btn_LayLai.Click += new System.EventHandler(this.btn_LayLai_Click);

            txtKetQua.Text = "";
        }

        TaiKhoanDAO taiKhoanDAO = new TaiKhoanDAO();

        private void btn_LayLai_Click(object sender, EventArgs e)
        {
            string email = txtEmaildky.Text.Trim();

            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Vui lòng nhập email đăng ký!");
                return;
            }

            string matKhau = taiKhoanDAO.LayMatKhauTheoEmail(email);

            if (matKhau != null)
            {
                txtKetQua.ForeColor = Color.Blue;
                txtKetQua.Text = "Mật khẩu của bạn là: " + matKhau;
            }
            else
            {
                txtKetQua.ForeColor = Color.Red;
                txtKetQua.Text = "Email này chưa được đăng ký!";
            }
        }

        private void QuenMatKhau_Load(object sender, EventArgs e)
        {

        }
    }
}
