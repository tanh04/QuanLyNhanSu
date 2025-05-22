using System;
using System.Collections;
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
        FormHopDong hopDong;
        FormBaoHiem baoHiem;
        FormPhanQuyen phanQuyen;

        //Form kế toán
        FormChamCong chamCong;
        FormTinhLuong tinhLuong;
        FormThuong thuong;
        FormPhat phat;

        //Form Nhân viên
        HoSoNhanVien hoSoNhanVien;


        private TaiKhoanDTO taiKhoan;
        private string MaNhanVien;
        private bool CoQuyen(Button btn)
        {
            if (btn.Tag == null)
            {
                MessageBox.Show("Nút này chưa được gán mã chức năng (Tag).", "Lỗi phân quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            string maChucNang = btn.Tag.ToString();
            List<string> quyenDuocCap = PhanQuyenChucNangBUS.LayDanhSachMaChucNangTheoVaiTro(taiKhoan.MaVaiTro);  // Sử dụng MaVaiTro

            if (!quyenDuocCap.Contains(maChucNang))
            {
                MessageBox.Show("Bạn không có quyền truy cập chức năng này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }



        public QuanLy(TaiKhoanDTO taiKhoan)
        {
            InitializeComponent();
            this.taiKhoan = taiKhoan;
            mdiProp();

            GanMaChucNangChoButton(); // Gán mã chức năng ở đây
        }

        private void GanMaChucNangChoButton()
        {

            btn_BaoHiem.Tag = "CN01"; //Quản lý bảo hiểm
            btn_HopDong.Tag = "CN03"; //Quản lý hợp đồng
            btn_TrinhDo.Tag = "CN06"; //Quản lý trình độ
            btn_ChamCong.Tag = "CN08"; //Quản lý chấm công
            btn_TinhLuong.Tag = "CN09"; //Quản lý tính lương
            btn_Thuong.Tag = "CN10"; //Quản lý thưởng
            btn_Phat.Tag = "CN11"; //Quản lý phạt
            //btn_PhanQuyen.Tag = "Phân quyền chức năng";
            btn_NhanVien.Tag = "CN04"; //Quản lý nhân viên
            // btn_dashboard.Tag = "Dashboard";
            btn_ChucVu.Tag = "CN02"; //Quản lý chức vụ
            btn_PhongBan.Tag = "CN05"; //Quản lý phòng ban
            btn_ThongTin.Tag = "CN13"; //Thông tin nhân viên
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
            if (!CoQuyen(btn_NhanVien)) return; // Kiểm tra quyền truy cập chức năng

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
            if (!CoQuyen(btn_dashboard)) return; // Kiểm tra quyền truy cập chức năng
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
            if (!CoQuyen(btn_ChucVu)) return; // Kiểm tra quyền truy cập chức năng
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
            if (!CoQuyen(btn_PhongBan)) return; // Kiểm tra quyền truy cập chức năng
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
            if (!CoQuyen(btn_TrinhDo)) return; // Kiểm tra quyền truy cập chức năng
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
            if (!CoQuyen(btn_HopDong)) return; // Kiểm tra quyền truy cập chức năng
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
            if (!CoQuyen(btn_BaoHiem)) return; // Kiểm tra quyền truy cập chức năng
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
                phanQuyen = new FormPhanQuyen(taiKhoan);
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

        //Form chức năng kế toán
        private void btn_ChamCong_Click(object sender, EventArgs e)
        {
            if (!CoQuyen(btn_ChamCong)) return; // Kiểm tra quyền truy cập chức năng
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
            if (!CoQuyen(btn_TinhLuong)) return; // Kiểm tra quyền truy cập chức năng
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
            if (!CoQuyen(btn_Thuong)) return; // Kiểm tra quyền truy cập chức năng
            try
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
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi mở form Thưởng: " + ex.Message);
            }
        }

        private void Thuong_FormClosed(object sender, FormClosedEventArgs e)
        {
            thuong = null;
        }

        private void btn_Phat_Click(object sender, EventArgs e)
        {
            if (!CoQuyen(btn_Phat)) return; // Kiểm tra quyền truy cập chức năng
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
        private void btn_ThongTin_Click(object sender, EventArgs e)
        {
            if (!CoQuyen(btn_ThongTin)) return;
            if (hoSoNhanVien == null)
            {
                hoSoNhanVien = new HoSoNhanVien();
                hoSoNhanVien.FormClosed += HoSoNhanVien_FormClosed; ;
                hoSoNhanVien.MdiParent = this;
                hoSoNhanVien.Dock = DockStyle.Fill;
                hoSoNhanVien.Show();
            }
            else
            {
                hoSoNhanVien.Activate();
            }
        }

        private void HoSoNhanVien_FormClosed(object sender, FormClosedEventArgs e)
        {
            hoSoNhanVien = null;
        }
    }

}
