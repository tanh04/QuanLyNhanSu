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
    public partial class NhanVien : Form
    {
        ThongTinNV thongTinNV;
        XemChamCong xemChamCong;

        private string MaNhanVien;

        // Modified constructor to accept MaNhanVien
        public NhanVien(string maNhanVien)
        {
            InitializeComponent();
            mdiProp();
            this.MaNhanVien = maNhanVien; // Set MaNhanVien here
        }

        private void mdiProp()
        {
            this.IsMdiContainer = true; // Set the form as MDI Parent

            var mdiClient = Controls.OfType<MdiClient>().FirstOrDefault();

            if (mdiClient != null)
            {
                this.SetBevel(false); // Call SetBevel after checking MdiClient
                mdiClient.BackColor = Color.FromArgb(232, 234, 237); // Set background color
            }
            else
            {
                MessageBox.Show("MdiClient not found! The form may not have rendered yet.");
            }
        }

        private void btn_ThongTin_Click(object sender, EventArgs e)
        {
            if (thongTinNV == null)
            {
                thongTinNV = new ThongTinNV(MaNhanVien);
                thongTinNV.FormClosed += ThongTinNV_FormClosed; ;
                thongTinNV.MdiParent = this;
                thongTinNV.Dock = DockStyle.Fill;
                thongTinNV.Show();
            }
            else
            {
                thongTinNV.Activate();
            }
        }

        private void ThongTinNV_FormClosed(object sender, FormClosedEventArgs e)
        {
            thongTinNV = null;
        }

        private void btn_DangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn đăng xuất?", "Notification", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                this.Hide();
                DangNhap dangNhap = new DangNhap();
                dangNhap.ShowDialog();
            }
        }

        private void btn_ChamCong_Click(object sender, EventArgs e)
        {
            if (xemChamCong == null)
            {
                // Pass MaNhanVien to XemChamCong form
                xemChamCong = new XemChamCong(MaNhanVien);
                xemChamCong.FormClosed += XemChamCong_FormClosed;
                xemChamCong.MdiParent = this;
                xemChamCong.Dock = DockStyle.Fill;
                xemChamCong.Show();
            }
            else
            {
                xemChamCong.Activate();
            }
        }
        private void XemChamCong_FormClosed(object sender, FormClosedEventArgs e)
        {
            xemChamCong = null;
        }

        private void NhanVien_Load(object sender, EventArgs e)
        {

        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn đăng xuất không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                this.Hide();
                DangNhap dangNhap = new DangNhap();
                dangNhap.ShowDialog();
            }
        }
    }

}
