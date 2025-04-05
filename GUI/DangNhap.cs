using System;
using System.Windows.Forms;

namespace QuanLyNhanSu
{
    public partial class HoSoNhanVien : Form
    {
        private TaiKhoanBUS taiKhoanBUS = new TaiKhoanBUS();

        public HoSoNhanVien()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
{
    string tenTaiKhoan = txtTenTaiKhoan.Text;
    string matKhau = txtMatKhau.Text;

    // Check for empty inputs
    if (string.IsNullOrEmpty(tenTaiKhoan) || string.IsNullOrEmpty(matKhau))
    {
        MessageBox.Show("Please enter your credentials!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return;
    }

    // Validate login
    TaiKhoanDTO taiKhoan = taiKhoanBUS.DangNhap(tenTaiKhoan, matKhau);

    if (taiKhoan != null)
    {
        MessageBox.Show("Đăng nhập thành công!", "Notification", MessageBoxButtons.OK, MessageBoxIcon.Information);

        // Depending on the role, navigate accordingly
        switch (taiKhoan.MaVaiTro)
        {
            case "QL": // Manager
                QuanLy formQuanLy = new QuanLy();
                formQuanLy.ShowDialog();
                break;
            case "KT": // Accountant
                KeToan formKeToan = new KeToan();
                formKeToan.ShowDialog();
                break;
            case "NV": // Employee
                // Pass MaNhanVien to the NhanVien form
                NhanVien formNhanVien = new NhanVien(taiKhoan.MaNhanVien);
                formNhanVien.ShowDialog();
                break;
            default:
                MessageBox.Show("Invalid role!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                break;
        }

        this.Hide(); // Hide the login form
    }
    else
    {
        MessageBox.Show("Incorrect username or password!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}

        private void link_QuenMatKhau_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            QuenMatKhau formQuenMatKhau = new QuenMatKhau();
            formQuenMatKhau.ShowDialog();
        }
    }
}
