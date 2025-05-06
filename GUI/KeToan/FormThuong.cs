
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyNhanSu
{
    public partial class FormThuong : Form
    {
        public FormThuong()
        {
            InitializeComponent();
            this.Load += FormThuong_Load;
            btnCapNhat.Click += btnCapNhat_Click;
            btnLuu.Click += btnLuu_Click;
            btnDanhSach.Click += btnDanhSach_Click;
            btn_TimKiem.Click += btnTimKiem_Click;
        }

        private void FormThuong_Load(object sender, EventArgs e)
        {
            dgvThuong.Columns.Add("MaThuong", "Mã Thưởng");
            dgvThuong.Columns.Add("MaNhanVien", "Mã Nhân Viên");
            dgvThuong.Columns.Add("LyDo", "Lý Do");
            dgvThuong.Columns.Add("SoTien", "Số Tiền");
            dgvThuong.Columns.Add("NgayThuong", "Ngày Thưởng");

            LoadComboBoxThangNam();
        }

        private void LoadComboBoxThangNam()
        {
            cboThang.Items.Clear();
            for (int i = 1; i <= 12; i++)
                cboThang.Items.Add(i);

            int year = DateTime.Now.Year;
            cboNam.Items.Clear();
            for (int i = year - 3; i <= year + 1; i++)
                cboNam.Items.Add(i);

            cboThang.SelectedItem = DateTime.Now.Month;
            cboNam.SelectedItem = DateTime.Now.Year;
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            int thang = Convert.ToInt32(cboThang.SelectedItem);
            int nam = Convert.ToInt32(cboNam.SelectedItem);

            var danhSachThuong = ThuongBUS.TinhDanhSachThuong(thang, nam);

            dgvThuong.Rows.Clear();
            foreach (var t in danhSachThuong)
            {
                dgvThuong.Rows.Add(t.MaThuong, t.MaNhanVien, t.LyDo, t.SoTien, t.NgayThuong.ToShortDateString());
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            int thang = Convert.ToInt32(cboThang.SelectedItem);
            int nam = Convert.ToInt32(cboNam.SelectedItem);

            var danhSachDaCo = ThuongDAO.LayThuongTheoThangNam(thang, nam);

            foreach (DataGridViewRow row in dgvThuong.Rows)
            {
                if (row.IsNewRow) continue;

                ThuongDTO thuong = new ThuongDTO
                {
                    MaThuong = row.Cells["MaThuong"].Value.ToString(),
                    MaNhanVien = row.Cells["MaNhanVien"].Value.ToString(),
                    LyDo = row.Cells["LyDo"].Value.ToString(),
                    SoTien = Convert.ToInt32(row.Cells["SoTien"].Value),
                    NgayThuong = Convert.ToDateTime(row.Cells["NgayThuong"].Value)
                };

                bool daTonTai = danhSachDaCo.Any(t =>
                    t.MaNhanVien == thuong.MaNhanVien &&
                    t.LyDo == thuong.LyDo &&
                    t.NgayThuong.Date == thuong.NgayThuong.Date);

                if (!daTonTai)
                    ThuongDAO.ThemThuong(thuong);
            }

            MessageBox.Show("Đã lưu vào cơ sở dữ liệu.");
        }

        private void btnDanhSach_Click(object sender, EventArgs e)
        {
            int thang = Convert.ToInt32(cboThang.SelectedItem);
            int nam = Convert.ToInt32(cboNam.SelectedItem);

            var danhSach = ThuongDAO.LayThuongTheoThangNam(thang, nam);

            dgvThuong.Rows.Clear();
            foreach (var t in danhSach)
            {
                dgvThuong.Rows.Add(t.MaThuong, t.MaNhanVien, t.LyDo, t.SoTien, t.NgayThuong.ToShortDateString());
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim().ToLower();
            int thang = Convert.ToInt32(cboThang.SelectedItem);
            int nam = Convert.ToInt32(cboNam.SelectedItem);

            var danhSach = ThuongDAO.LayThuongTheoThangNam(thang, nam);

            var ketQua = danhSach.Where(t =>
                t.MaNhanVien.ToLower().Contains(tuKhoa) ||
                t.MaThuong.ToLower().Contains(tuKhoa)).ToList();

            dgvThuong.Rows.Clear();
            foreach (var t in ketQua)
            {
                dgvThuong.Rows.Add(t.MaThuong, t.MaNhanVien, t.LyDo, t.SoTien, t.NgayThuong.ToShortDateString());
            }

            if (ketQua.Count == 0)
                MessageBox.Show("Không tìm thấy kết quả phù hợp.");
        }
    }
}
