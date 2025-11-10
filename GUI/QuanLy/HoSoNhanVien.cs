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
    public partial class HoSoNhanVien: Form
    {
        public HoSoNhanVien()
        {
            InitializeComponent();
        }

        private void btn_Search_Click(object sender, EventArgs e)
        {
            string maNV = txt_MaNhanVien.Text.Trim();

            if (string.IsNullOrEmpty(maNV))
            {
                MessageBox.Show("Vui lòng nhập mã nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Xóa các form con cũ trước khi nạp lại
            panelThongTinNV.Controls.Clear();
            //BangChamCong.Controls.Clear();

            try
            {
                // Hiển thị ThongTinNV
                ThongTinNV frmThongTin = new ThongTinNV(maNV);
                frmThongTin.TopLevel = false;
                frmThongTin.FormBorderStyle = FormBorderStyle.None;
                frmThongTin.Dock = DockStyle.Fill;
                panelThongTinNV.Controls.Add(frmThongTin);
                frmThongTin.Show();

                // Hiển thị XemChamCong
                XemChamCong frmChamCong = new XemChamCong(maNV);
                frmChamCong.TopLevel = false;
                frmChamCong.FormBorderStyle = FormBorderStyle.None;
                frmChamCong.Dock = DockStyle.Fill;
                //BangChamCong.Controls.Add(frmChamCong);
                frmChamCong.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi hiển thị hồ sơ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
