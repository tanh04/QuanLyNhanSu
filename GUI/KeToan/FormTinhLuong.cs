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
    public partial class FormTinhLuong : Form
    {
        private List<TinhLuongDTO> danhSachLuong = new List<TinhLuongDTO>();

        public FormTinhLuong()
        {
            InitializeComponent();

            this.Load += FormTinhLuong_Load;
            btn_DanhSach.Click += Btn_DanhSach_Click;
            btn_TimKiem.Click += Btn_TimKiem_Click;
            btn_CapNhat.Click += Btn_CapNhat_Click;
            btn_Xoa.Click += Btn_Xoa_Click;
            btn_Luu.Click += Btn_Luu_Click;

            cbThang.SelectedIndexChanged += CbThang_SelectedIndexChanged;
            cbNam.SelectedIndexChanged += CbNam_SelectedIndexChanged;

            LoadComboBoxThangNam();
        }
        private void CbThang_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDanhSachLuong();
        }

        private void CbNam_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDanhSachLuong();
        }
        private void FormTinhLuong_Load(object sender, EventArgs e)
        {
            int thang = cbThang.SelectedItem != null ? (int)cbThang.SelectedItem : DateTime.Now.Month;
            int nam = cbNam.SelectedItem != null ? (int)cbNam.SelectedItem : DateTime.Now.Year;
          
            TinhLuongBUS.TinhLuongChoThangNam(thang, nam);
            
            LoadDanhSachLuong();
        }

        private void LoadComboBoxThangNam()
        {
            cbThang.Items.Clear();
            for (int i = 1; i <= 12; i++)
                cbThang.Items.Add(i);

            int year = DateTime.Now.Year;
            cbNam.Items.Clear();
            for (int i = year - 5; i <= year + 1; i++)
                cbNam.Items.Add(i);

            cbThang.SelectedItem = DateTime.Now.Month;
            cbNam.SelectedItem = DateTime.Now.Year;
        }

        private void LoadDanhSachLuong()
        {
            dgvLuong.Rows.Clear();

            danhSachLuong = TinhLuongBUS.LayTatCaTinhLuong();

            int thang = cbThang.SelectedItem != null ? (int)cbThang.SelectedItem : 0;
            int nam = cbNam.SelectedItem != null ? (int)cbNam.SelectedItem : 0;

            var dsLoc = danhSachLuong;

            // Lọc theo tháng, năm nếu chọn
            if (thang > 0)
                dsLoc = dsLoc.Where(x => x.Thang == thang).ToList();
            if (nam > 0)
                dsLoc = dsLoc.Where(x => x.Nam == nam).ToList();

            foreach (var item in dsLoc)
            {
                dgvLuong.Rows.Add(
                    item.MaTinhLuong,
                    item.MaNhanVien,
                    item.TenNhanVien,
                    item.MaChucVu,
                    item.LuongCoBan.ToString("N0"),
                     item.PhuCap.ToString("N0"),
                    CalculateTienDongBH(item.MaNhanVien).ToString("N0"),
                    GetTongTienThuong(item.MaNhanVien, item.Thang, item.Nam).ToString("N0"),
                    GetTongTienPhat(item.MaNhanVien, item.Thang, item.Nam).ToString("N0"),
                    item.TongLuong.ToString("N0"),
                    item.NgayTinhLuong.ToString("dd/MM/yyyy")
                );
            }
        }
        private decimal CalculateTienDongBH(string maNhanVien)
        {
            return BaoHiemBus.TinhTienBaoHiemNhanVien(maNhanVien);
        }

        private decimal GetTongTienThuong(string maNhanVien, int thang, int nam)
        {
            return ThuongDAO.LayTongTienThuongTheoNhanVien(maNhanVien, thang, nam);
        }

        private decimal GetTongTienPhat(string maNhanVien, int thang, int nam)
        {
            return PhatDAO.LayTongTienPhatTheoNhanVien(maNhanVien, thang, nam);
        }


        private void Btn_DanhSach_Click(object sender, EventArgs e)
        {
            LoadDanhSachLuong();
        }

        private void Btn_TimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim().ToLower();
            var ketQua = danhSachLuong.Where(x =>
                x.MaNhanVien.ToLower().Contains(keyword) ||
                x.TenNhanVien.ToLower().Contains(keyword)
            ).ToList();

            dgvLuong.Rows.Clear();

            foreach (var item in ketQua)
            {
                dgvLuong.Rows.Add(
                    item.MaTinhLuong,
                    item.MaNhanVien,
                    item.TenNhanVien,
                    item.MaChucVu,
                    item.LuongCoBan.ToString("N0"),
                    item.PhuCap.ToString("N0"), 
                    CalculateTienDongBH(item.MaNhanVien).ToString("N0"),
                    GetTongTienThuong(item.MaNhanVien, item.Thang, item.Nam),
                    GetTongTienPhat(item.MaNhanVien, item.Thang, item.Nam),

                    item.TongLuong.ToString("N0"),
                    item.NgayTinhLuong.ToString("dd/MM/yyyy")
                );
            }
        }

        private void Btn_CapNhat_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng cập nhật chưa được triển khai.");
        }

        private void Btn_Xoa_Click(object sender, EventArgs e)
        {
            if (dgvLuong.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một bản ghi để xóa.");
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc muốn xóa bản ghi đã chọn?", "Xác nhận", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                string maTinhLuong = dgvLuong.SelectedRows[0].Cells["MaTinhLuong"].Value.ToString();
                bool kq = TinhLuongBUS.XoaTinhLuong(maTinhLuong);

                if (kq)
                {
                    MessageBox.Show("Xóa thành công.");
                    LoadDanhSachLuong();
                }
                else
                {
                    MessageBox.Show("Xóa thất bại.");
                }
            }
        }

        private void Btn_Luu_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Chức năng lưu chưa được triển khai.");
        }
    }
}
