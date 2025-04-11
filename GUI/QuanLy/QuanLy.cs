using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Collections.Specialized.BitVector32;

namespace QuanLyNhanSu
{
    public partial class QuanLy: Form
    {
        FormDashboard dashboard;
        //Quản lý
        FormChucVu chucVu;
        FormNhanVien nhanVien;
        FormPhongBan phongBan;
        FormTrinhDo trinhDo;
       
        //Điều khoản
        FormHopDong hopDong;
        FormBaoHiem baoHiem;
        FormPhanQuyen phanQuyen;

        //private string tenNguoiDung;
        //private string vaiTro;


        public QuanLy()
        {
            InitializeComponent();
            //this.tenNguoiDung = tenNguoiDung;
            //this.vaiTro = vaiTro;
            mdiProp();
            //this.Load += QuanLy_Load;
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

     

        private void btn_NhanVien_Click(object sender, EventArgs e)
        {
            if (nhanVien == null)
            {
                nhanVien = new FormNhanVien();
                nhanVien.FormClosed += NhanVien_FormClosed;
                nhanVien.MdiParent = this;
                nhanVien.Dock = DockStyle.Fill;
                nhanVien.Show();
            }
            else
            {
                nhanVien.Activate();
            }
        }

        private void NhanVien_FormClosed(object sender, FormClosedEventArgs e)
        {
            nhanVien = null;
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

        private void btn_ChucVu_Click(object sender, EventArgs e)
        {
            if (chucVu == null)
            {
                chucVu = new FormChucVu();
                chucVu.FormClosed += ChucVu_FormClosed;
                chucVu.MdiParent = this;
                chucVu.Dock = DockStyle.Fill;
                chucVu.Show();
            }
            else
            {
                chucVu.Activate();
            }
        }
        private void ChucVu_FormClosed(object sender, FormClosedEventArgs e)
        {
            chucVu = null;
        }

        private void btn_PhongBan_Click(object sender, EventArgs e)
        {
            if (phongBan == null)
            {
                phongBan = new FormPhongBan();
                phongBan.FormClosed += PhongBan_FormClosed;
                phongBan.MdiParent = this;
                phongBan.Dock = DockStyle.Fill;
                phongBan.Show();
            }
            else
            {
                phongBan.Activate();
            }
        }
        private void PhongBan_FormClosed(object sender, FormClosedEventArgs e)
        {
            phongBan = null;
        }

        private void btn_TrinhDo_Click(object sender, EventArgs e)
        {
            if (trinhDo == null)
            {
                trinhDo = new FormTrinhDo();
                trinhDo.FormClosed += TrinhDo_FormClosed;
                trinhDo.MdiParent = this;
                trinhDo.Dock = DockStyle.Fill;
                trinhDo.Show();
            }
            else
            {
                trinhDo.Activate();
            }
        }
        private void TrinhDo_FormClosed(object sender, FormClosedEventArgs e)
        {
            trinhDo = null;
        }

        private void btn_HopDong_Click(object sender, EventArgs e)
        {
            if (hopDong == null)
            {
                hopDong = new FormHopDong();
                hopDong.FormClosed += HopDong_FormClosed;
                hopDong.MdiParent = this;
                hopDong.Dock = DockStyle.Fill;
                hopDong.Show();
            }
            else
            {
                hopDong.Activate();
            }
        }
        private void HopDong_FormClosed(object sender, FormClosedEventArgs e)
        {
            hopDong = null;
        }

        private void btn_BaoHiem_Click(object sender, EventArgs e)
        {
            if (baoHiem == null)
            {
                baoHiem = new FormBaoHiem();
                baoHiem.FormClosed += BaoHiem_FormClosed;
                baoHiem.MdiParent = this;
                baoHiem.Dock = DockStyle.Fill;
                baoHiem.Show();
            }
            else
            {
                baoHiem.Activate();
            }
        }
        private void BaoHiem_FormClosed(object sender, FormClosedEventArgs e)
        {
            baoHiem = null;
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

        private void btn_PhanQuyen_Click(object sender, EventArgs e)
        {
            if (phanQuyen == null)
            {
                phanQuyen = new FormPhanQuyen();
                phanQuyen.FormClosed += PhanQuyen_FormClosed;
                phanQuyen.MdiParent = this;
                phanQuyen.Dock = DockStyle.Fill;
                phanQuyen.Show();
            }
            else
            {
                phanQuyen.Activate();
            }
        }

        private void PhanQuyen_FormClosed(object sender, FormClosedEventArgs e)
        {
            phanQuyen = null;
        }
    }

}
