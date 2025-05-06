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
    public partial class KeToan: Form
    {
        FormDashboard dashboard;
        FormChamCong chamCong;
        FormTinhLuong tinhLuong;
        //Điều khoản
        FormHopDong hopDong;
        FormBaoHiem baoHiem;
        FormThuong thuong;
        FormPhat phat;

        public KeToan()
        {
            InitializeComponent();
            mdiProp();
        }
        private void mdiProp()
        {
            this.IsMdiContainer = true; // Đặt form làm MDI Parent

            var mdiClient = Controls.OfType<MdiClient>().FirstOrDefault();

            if (mdiClient != null)
            {
                this.SetBevel(false); // Gọi hàm SetBevel sau khi kiểm tra MdiClient
                mdiClient.BackColor = Color.FromArgb(232, 234, 237); // Đặt màu nền
            }
            else
            {
                MessageBox.Show("MdiClient không tìm thấy! Có thể form chưa được render xong.");
            }
        }
        private void btn_ChamCong_Click(object sender, EventArgs e)
        {
            if (chamCong == null)
            {
                chamCong = new FormChamCong();
                chamCong.FormClosed += ChamCong_FormClosed;
                chamCong.MdiParent = this;
                chamCong.Dock = DockStyle.Fill;
                chamCong.Show();
            }
            else
            {
                chamCong.Activate();
            }
        }
        private void ChamCong_FormClosed(object sender, FormClosedEventArgs e)
        {
            chamCong = null;
        }

        private void btn_TinhLuong_Click(object sender, EventArgs e)
        {
            if (tinhLuong == null)
            {
                tinhLuong = new FormTinhLuong();
                tinhLuong.FormClosed += TinhLuong_FormClosed;
                tinhLuong.MdiParent = this;
                tinhLuong.Dock = DockStyle.Fill;
                tinhLuong.Show();
            }
            else
            {
                tinhLuong.Activate();
            }
        }
        private void TinhLuong_FormClosed(object sender, FormClosedEventArgs e)
        {
            tinhLuong = null;
        }

        private void btn_Thuong_Click(object sender, EventArgs e)
        {
            if (thuong == null)
            {
                thuong = new FormThuong();
                thuong.FormClosed += Thuong_FormClosed;
                thuong.MdiParent = this;
                thuong.Dock = DockStyle.Fill;
                thuong.Show();
            }
            else
            {
                thuong.Activate();
            }
        }
        private void Thuong_FormClosed(object sender, FormClosedEventArgs e)
        {
            thuong = null;
        }

        private void btn_Phat_Click(object sender, EventArgs e)
        {
            if (phat == null)
            {
                phat = new FormPhat();
                phat.FormClosed += Phat_FormClosed;
                phat.MdiParent = this;
                phat.Dock = DockStyle.Fill;
                phat.Show();
            }
            else
            {
                phat.Activate();
            }
        }
        private void Phat_FormClosed(object sender, FormClosedEventArgs e)
        {
            phat = null;
        }

        private void btn_ThongKe_Click(object sender, EventArgs e)
        {

        }

        //private void btn_DangXuat_Click(object sender, EventArgs e)
        //{
        //    if (MessageBox.Show("Bạn có muốn đăng xuất không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
        //    {
        //        this.Hide();
        //        DangNhap dangNhap = new DangNhap();
        //        dangNhap.ShowDialog();
        //    }

        //}

        private void btn_dashboard_Click(object sender, EventArgs e)
        {
            if (dashboard == null)
            {
                dashboard = new FormDashboard();
                dashboard.FormClosed += Dashboard_FormClosed;
                dashboard.MdiParent = this;
                dashboard.Dock = DockStyle.Fill; // Form sẽ chiếm toàn bộ vùng làm việc
                dashboard.Show();
            }
            else
            {
                dashboard.Activate();
            }
        }
        private void Dashboard_FormClosed(object sender, FormClosedEventArgs e)
        {
            dashboard = null;
        }

        private void btn_DangXuat_Click(object sender, EventArgs e)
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
