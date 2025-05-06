using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyNhanSu
{
    public partial class LuongCoBan : Form
    {
        public LuongCoBan()
        {
            InitializeComponent();
            this.btnThem.Click += btnThem_Click;
           // this.CapNhat_Click += CapNhat_Click;
        }

        private void CapNhat_Click(object sender, EventArgs e)
        {
            dgvTheoNgay.AutoGenerateColumns = false;
            dgvTheoNgay.DataSource =TinhLuongBUS.LayTatCaLuongCoBan();
        }

        // Tìm kiếm lương theo mã nhân viên hoặc chức vụ
        // Thêm mới lương cho nhân viên
        private void btnThem_Click(object sender, EventArgs e)
        {
            FormThemLuong formThem = new FormThemLuong();
            dgvTheoNgay.DataSource = TinhLuongBUS.LayTatCaLuongCoBan(); 
            formThem.ShowDialog();
        }
    }
}
