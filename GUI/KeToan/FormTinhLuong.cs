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
        public FormTinhLuong()
        {

            InitializeComponent();
            this.Load += new System.EventHandler(this.FormTinhLuong_Load);

        }
        private List<TinhLuongDTO> danhSachHienTai = new List<TinhLuongDTO>();

        private void FormTinhLuong_Load(object sender, EventArgs e)
        {
            dgvLuong.AutoGenerateColumns = false;
            LoadComboBoxThangNam();

        }

        private void LoadComboBoxThangNam()
        {
            cbThang.Items.Clear();
            for (int i = 1; i <= 12; i++)
                cbThang.Items.Add(i);

            int year = DateTime.Now.Year;
            cbNam.Items.Clear();
            for (int i = year - 3; i <= year + 1; i++)
                cbNam.Items.Add(i);

            cbThang.SelectedItem = DateTime.Now.Month;
            cbNam.SelectedItem = DateTime.Now.Year;
        }
        private void cbThang_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadLuongTheoThangNam();
        }

        private void cbNam_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadLuongTheoThangNam();
        }

        private void LoadLuongTheoThangNam()
        {
            if (cbThang.SelectedItem == null || cbNam.SelectedItem == null)
                return;

            int thang = (int)cbThang.SelectedItem;
            int nam = (int)cbNam.SelectedItem;

            var danhSach = TinhLuongDAO.GetAll()
                .Where(x => x.Thang == thang && x.Nam == nam)
                .ToList();

            dgvLuong.DataSource = danhSach;
        }
        private void btn_CapNhat_Click(object sender, EventArgs e)
        {

            if (!GetThangNam(out int thang, out int nam)) return;

            danhSachHienTai = TinhLuongDAO.LayDanhSachCanCapNhat(thang, nam);
            dgvLuong.DataSource = danhSachHienTai;
        }

        private void btn_Luu_Click(object sender, EventArgs e)
        {
            if (danhSachHienTai == null || danhSachHienTai.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để lưu.");
                return;
            }

            foreach (var dto in danhSachHienTai)
            {
                TinhLuongDAO.Insert(dto);
            }

            MessageBox.Show("Lưu thành công!");
            btn_DanhSach_Click(null, null); // Cập nhật lại danh sách
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (dgvLuong.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa.");
                return;
            }

            var dto = dgvLuong.CurrentRow.DataBoundItem as TinhLuongDTO;
            if (dto == null || dto.MaTinhLuong == 0)
            {
                MessageBox.Show("Không thể xác định bản ghi để xóa.");
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc muốn xóa bản ghi này?", "Xác nhận", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                TinhLuongDAO.Delete(dto.MaTinhLuong);
                MessageBox.Show("Xóa thành công!");
                btn_DanhSach_Click(null, null); // Làm mới danh sách
            }
        }

        private void btn_DanhSach_Click(object sender, EventArgs e)
        {
            if (!GetThangNam(out int thang, out int nam)) return;

            danhSachHienTai = TinhLuongDAO.GetAll()
                .Where(x => x.Thang == thang && x.Nam == nam)
                .ToList();

            dgvLuong.DataSource = danhSachHienTai;
        }

        private bool GetThangNam(out int thang, out int nam)
        {
            thang = 0;
            nam = 0;
            if (cbThang.SelectedItem == null || cbNam.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn tháng và năm.");
                return false;
            }
            thang = (int)cbThang.SelectedItem;
            nam = (int)cbNam.SelectedItem;
            return true;
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.ToLower().Trim();

            // Nếu danhSachHienTai rỗng thì lấy từ DB (theo tháng năm hiện tại)
            if (danhSachHienTai == null || danhSachHienTai.Count == 0)
            {
                if (!GetThangNam(out int thang, out int nam)) return;

                danhSachHienTai = TinhLuongDAO.GetAll()
                    .Where(x => x.Thang == thang && x.Nam == nam)
                    .ToList();
            }

            var ketQua = danhSachHienTai.Where(dto =>
                dto.MaNhanVien.ToLower().Contains(tuKhoa) ||
                dto.MaTinhLuong.ToString().ToLower().Contains(tuKhoa)
            ).ToList();

            dgvLuong.DataSource = ketQua;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            LuongCoBan formLuongCoBan = new LuongCoBan();
            formLuongCoBan.Show();
        }
    }

}

