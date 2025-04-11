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
        FormChamCong cong;
        FormTinhLuong tinhLuong;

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
        private void btn_Cong_Click(object sender, EventArgs e)
        {
            if (cong == null)
            {
                cong = new FormChamCong();
                cong.FormClosed += Cong_FormClosed;
                cong.MdiParent = this;
                cong.Dock = DockStyle.Fill;
                cong.Show();
            }
            else
            {
                cong.Activate();
            }
        }
        private void Cong_FormClosed(object sender, FormClosedEventArgs e)
        {
            cong = null;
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

        private void btn_ThongKe_Click(object sender, EventArgs e)
        {

        }

        private void btn_DangXuat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn đăng xuất không?", "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                this.Hide();
                // HoSoNhanVien dangNhap = new HoSoNhanVien();
                DangNhap dangNhap = new DangNhap();
                dangNhap.ShowDialog();
            }

        }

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
    }

}
