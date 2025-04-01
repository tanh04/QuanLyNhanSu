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
    public partial class DangNhap : Form
    {
        public DangNhap()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenTaiKhoan = txtTenTaiKhoan.Text;
            string matKhau = txtMatKhau.Text;

            // Check for empty fields
            if (string.IsNullOrEmpty(tenTaiKhoan) || string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            // Try to authenticate
            TaiKhoanDAO dao = new TaiKhoanDAO();
            TaiKhoanDTO taiKhoan = dao.KiemTraDangNhap(tenTaiKhoan, matKhau);

            // If login is successful, open corresponding form based on role
            if (taiKhoan != null)
            {
                MessageBox.Show("Đăng nhập thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Open the corresponding form based on user role
                switch (taiKhoan.MaVaiTro)
                {
                    case "QL": // Quản lý
                        QuanLy formQuanLy = new QuanLy();
                        formQuanLy.ShowDialog();
                        break;
                    case "KT": // Kế toán
                        KeToan formKeToan = new KeToan();
                        formKeToan.ShowDialog();
                        break;
                    case "NV": // Nhân viên
                        NhanVien formNhanVien = new NhanVien();
                        formNhanVien.ShowDialog();
                        break;
                    default:
                        MessageBox.Show("Vai trò không hợp lệ!");
                        break;
                }

                this.Hide(); // Hide the login form after successful login
            }
            else
            {
                MessageBox.Show("Tên tài khoản hoặc mật khẩu không chính xác!");
            }
        }

        // Sự kiện cho link "Quên mật khẩu"
        private void link_QuenMatKhau_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            // Mở form Quên mật khẩu
            QuenMatKhau formQuenMatKhau = new QuenMatKhau();
            formQuenMatKhau.ShowDialog();
        }
    }

}
