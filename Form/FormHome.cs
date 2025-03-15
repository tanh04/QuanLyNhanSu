using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyNhanSu
{
    public partial class FormHome : Form
    {
        FormDashboard dashboard;
        //Quản lý
        FromChucVu chucVu;
        FormNhanVien nhanVien;
        FormPhongBan phongBan;
        FormTrinhDo trinhDo;
        //Nhân sự
        FormChamCong chamCong;
        FormTinhLuong tinhLuong;
        //Điều khoản
        FormHopDong hopDong;
        FormBaoHiem baoHiem;
        FormThuong thuong;
        FormPhat phat;


        public FormHome()
        {
          
            InitializeComponent();
            mdiProp();

        }
        private void mdiProp()
        {
            this.SetBevel(false);
            Controls.OfType<MdiClient>().FirstOrDefault().BackColor = Color.FromArgb(232, 234, 237);
        }


        // Trạng thái mở rộng của các danh mục
        bool manageExpand = false;
        bool clauseExpand = false;
        bool employeeExpand = false;
        bool sidebarExpand = true;

        // *** MENU QUẢN LÝ ***
        private void manageTransition_Tick(object sender, EventArgs e)
        {
            if (manageExpand)
            {
                manageContainer.Height -= 10;
                if (manageContainer.Height <= 55)
                {
                    manageTransition.Stop();
                    manageExpand = false;
                }
            }
            else
            {
                manageContainer.Height += 10;
                if (manageContainer.Height >= 215)
                {
                    manageTransition.Stop();
                    manageExpand = true;
                }
            }
        }

        private void btn_manage_Click(object sender, EventArgs e)
        {
            manageTransition.Start();
        }

        // *** MENU ĐIỀU KHOẢN ***
        private void clauseTransition_Tick(object sender, EventArgs e)
        {
            if (clauseExpand)
            {
                clauseContainer.Height -= 10;
                if (clauseContainer.Height <= 55)
                {
                    clauseTransition.Stop();
                    clauseExpand = false;
                }
            }
            else
            {
                clauseContainer.Height += 10;
                if (clauseContainer.Height >= 215)
                {
                    clauseTransition.Stop();
                    clauseExpand = true;
                }
            }
        }

        private void btn_clause_Click(object sender, EventArgs e)
        {
            clauseTransition.Start();
        }

        // *** MENU NHÂN VIÊN ***
        

        private void employeeTransition_Tick(object sender, EventArgs e)
        {
            if (employeeExpand)
            {
                // Thu gọn
                employeeContainer.Height -= 10;
                if (employeeContainer.Height <= 55)
                {
                    employeeTransition.Stop();
                    employeeExpand = false;
                }
            }
            else
            {
                // Mở rộng
                employeeContainer.Height += 10;
                if (employeeContainer.Height >= 130)
                {
                    employeeTransition.Stop();
                    employeeExpand = true;
                }
            }
        }
        private void btn_employee_Click_1(object sender, EventArgs e)
        {
            employeeTransition.Start(); // Kích hoạt Timer khi nhấn nút
        }

        // *** THANH BÊN (SIDEBAR) ***
        private void sidebarTransition_Tick(object sender, EventArgs e)
        {
            if (sidebarExpand)
            {
                sidebar.Width -= 10;
                if (sidebar.Width <= 47)
                {
                    sidebarTransition.Stop();
                    sidebarExpand = false;
                }
            }
            else
            {
                sidebar.Width += 10;
                if (sidebar.Width >= 210)
                {
                    sidebarTransition.Stop();
                    sidebarExpand = true;
                }
            }
        }

        private void btn_home_Click(object sender, EventArgs e)
        {
            sidebarTransition.Start();
        }

        private void FormHome_Load(object sender, EventArgs e)
        {

        }

        private void btn_dashboard_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("Đã nhấn Dashboard"); // Debug xem có chạy vào đây không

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
            if(chucVu == null)
            {
                chucVu = new FromChucVu();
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

        private void btn_TrinhDo_Click_1(object sender, EventArgs e)
        {
            if (trinhDo == null)
            {
                trinhDo = new FormTrinhDo();
                trinhDo.FormClosed += TrinhDo_FormClosed1;
                trinhDo.MdiParent = this;
                trinhDo.Dock = DockStyle.Fill;
                trinhDo.Show();
            }
            else
            {
                trinhDo.Activate();
            }
        }
        private void TrinhDo_FormClosed1(object sender, FormClosedEventArgs e)
        {
            trinhDo = null;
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

        

        private void HopDong_Click(object sender, EventArgs e)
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
    }
}
