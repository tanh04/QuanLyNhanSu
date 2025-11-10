using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyNhanSu
{
    public partial class FormThuong : Form
    {
        private int currentPage = 1;
        private int pageSize = 20;
        private int totalRecords = 0;
        private int totalPages = 0;
        private ThuongBUS thuongBUS = new ThuongBUS();
        private NhanVienBUS nhanVienBUS = new NhanVienBUS();

        public FormThuong()
        {
            InitializeComponent();
            this.Load += FormThuong_Load;
            btn_TimKiem.Click += btnTimKiem_Click;
            this.dgvThuong.CellClick += dgvThuong_CellClick;

        }
        private void FormThuong_Load(object sender, EventArgs e)
        {
            dgvThuong.AutoGenerateColumns = false;
            dgvThuong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvThuong.MultiSelect = false;
            dgvThuong.ReadOnly = true;
            dgvThuong.AllowUserToAddRows = false;

            LoadComboBoxThangNam();

            cboThang.SelectedItem = DateTime.Now.Month;
            cboNam.SelectedItem = DateTime.Now.Year;

            cboThang.SelectedIndexChanged += (sender1, args1) =>
            {
                currentPage = 1;
                LoadDanhSachThuong();
            };

            cboNam.SelectedIndexChanged += (sender2, args2) =>
            {
                currentPage = 1;
                LoadDanhSachThuong();
            };

            LoadDanhSachThuong();
        }
        private void LoadDanhSachThuong()
        {
            try
            {
                int thang = Convert.ToInt32(cboThang.SelectedItem);
                int nam = Convert.ToInt32(cboNam.SelectedItem);

                var danhSachDaLuu = ThuongDAO.LayThuongTheoThangNam(thang, nam);
                var danhSachTuDong = ThuongDAO.TinhDanhSachThuong(thang, nam);

                var danhSachMoi = danhSachTuDong.Where(moi =>
                    !danhSachDaLuu.Any(luu =>
                        luu.MaNhanVien == moi.MaNhanVien &&
                        luu.NgayThuong.Date == moi.NgayThuong.Date &&
                        luu.LyDo == moi.LyDo)).ToList();

                // **Thêm phần thưởng mới tự tính vào CSDL**
                foreach (var thuongMoi in danhSachMoi)
                {
                    bool isSaved = thuongBUS.ThemThuong(thuongMoi);
                    if (!isSaved)
                    {
                        MessageBox.Show($"❌ Không lưu được thưởng cho {thuongMoi.MaNhanVien} - {thuongMoi.LyDo}");
                    }
                }

                // Cập nhật lại danh sách sau khi thêm
                danhSachDaLuu = ThuongDAO.LayThuongTheoThangNam(thang, nam);

                var tongHop = new List<ThuongDTO>();
                tongHop.AddRange(danhSachDaLuu);

                totalRecords = tongHop.Count;
                totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

                var danhSachPhanTrang = tongHop
                    .Skip((currentPage - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                dgvThuong.Rows.Clear();
                foreach (var t in danhSachPhanTrang)
                {
                    dgvThuong.Rows.Add(t.MaThuong, t.MaNhanVien, t.LyDo, t.SoTien, t.NgayThuong.ToShortDateString());
                }

                lblTrang.Text = $"Trang {currentPage} / {totalPages}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách thưởng: " + ex.Message);
            }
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
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaThuong.Text))
                {
                    MessageBox.Show("Vui lòng chọn dòng cần cập nhật từ bảng.");
                    return;
                }

                // Lấy dữ liệu mới từ TextBox
                string maThuong = txtMaThuong.Text.Trim();
                string maNhanVien = txtMaNhanVien.Text.Trim();
                string lyDo = txtLyDo.Text.Trim();
                string soTienText = txtSoTien.Text.Trim().Replace(",", "");
                bool isSoTienValid = int.TryParse(soTienText, out int soTien);
                DateTime ngayThuong = dtNgayThuong.Value.Date;

                if (string.IsNullOrEmpty(maNhanVien) || string.IsNullOrEmpty(lyDo) || !isSoTienValid)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ và đúng định dạng.");
                    return;
                }


                // ✅ Kiểm tra mã nhân viên có tồn tại hay không
                if (!nhanVienBUS.IsMaNhanVienExists(txtMaNhanVien.Text.Trim()))
                {
                    MessageBox.Show("Mã nhân viên không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Tạo DTO mới
                ThuongDTO thuong = new ThuongDTO
                {
                    MaThuong = maThuong,
                    MaNhanVien = maNhanVien,
                    LyDo = lyDo,
                    SoTien = soTien,
                    NgayThuong = ngayThuong
                };

                // Gọi BUS để cập nhật
                bool isUpdated = thuongBUS.CapNhatThuong(thuong);

                if (isUpdated)
                {
                    MessageBox.Show("Cập nhật thành công.");
                    LoadDanhSachThuong(); // hoặc btnDanhSach.PerformClick();
                }
                else
                {
                    MessageBox.Show("Không tìm thấy bản ghi cần cập nhật.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaThuong.Text) ||
                    string.IsNullOrWhiteSpace(txtMaNhanVien.Text) ||
                    string.IsNullOrWhiteSpace(txtLyDo.Text) ||
                    string.IsNullOrWhiteSpace(txtSoTien.Text))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin.");
                    return;
                }

                if (!decimal.TryParse(txtSoTien.Text, out decimal soTien) || soTien <= 0)
                {
                    MessageBox.Show("Số tiền phải là số dương hợp lệ.");
                    return;
                }
                string maThuong = txtMaThuong.Text.Trim();
                string maNhanVien = txtMaNhanVien.Text.Trim();

                bool maThuongTrung = ThuongDAO.MaThuongDaTonTai(maThuong);
                bool maNhanVienKhongTonTai = !NhanVienBUS.KiemTraTonTaiMaNhanVien(maNhanVien);

                if (maThuongTrung && maNhanVienKhongTonTai)
                {
                    MessageBox.Show("❌ Mã thưởng đã tồn tại và mã nhân viên không tồn tại!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                else if (maThuongTrung)
                {
                    MessageBox.Show("❌ Mã thưởng đã tồn tại. Vui lòng nhập mã khác.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else if (maNhanVienKhongTonTai)
                {
                    MessageBox.Show("❌ Mã nhân viên không tồn tại trong hệ thống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                ThuongDTO thuong = new ThuongDTO
                {
                    MaThuong = maThuong,
                    MaNhanVien = maNhanVien,
                    LyDo = txtLyDo.Text.Trim(),
                    SoTien = soTien,
                    NgayThuong = dtNgayThuong.Value.Date
                };

                // Kiểm tra bản ghi trùng
                var danhSachDaCo = ThuongDAO.LayThuongTheoThangNam(thuong.NgayThuong.Month, thuong.NgayThuong.Year);
                bool daTonTai = danhSachDaCo.Any(t =>
                    t.MaThuong == thuong.MaThuong ||
                    (t.MaNhanVien == thuong.MaNhanVien &&
                     t.LyDo == thuong.LyDo &&
                     t.NgayThuong.Date == thuong.NgayThuong.Date));

                if (daTonTai)
                {
                    MessageBox.Show("Bản ghi thưởng đã tồn tại hoặc mã thưởng đã được dùng.");
                    return;
                }

                thuongBUS.ThemThuong(thuong);
                MessageBox.Show("Đã thêm thưởng thành công.");

                txtMaThuong.Clear();
                txtMaNhanVien.Clear();
                txtLyDo.Clear();
                txtSoTien.Clear();

                LoadDanhSachThuong();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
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

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvThuong.SelectedRows.Count > 0)
                {
                    string maThuong = dgvThuong.SelectedRows[0].Cells["MaThuong"].Value.ToString();

                    if (MessageBox.Show("Bạn có chắc muốn xóa thưởng này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        bool isDeleted = thuongBUS.DeleteThuong(maThuong);

                        if (isDeleted)
                        {
                            MessageBox.Show("Xóa thưởng thành công.");
                            LoadDanhSachThuong(); // Hàm bạn dùng để load lại dgv
                        }
                        else
                        {
                            MessageBox.Show("Xóa thưởng thất bại.");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn thưởng cần xóa.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }

        }

        private void dgvThuong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvThuong.Rows[e.RowIndex];

                txtMaThuong.Text = row.Cells["MaThuong"].Value?.ToString();
                txtMaNhanVien.Text = row.Cells["MaNhanVien"].Value?.ToString();
                txtLyDo.Text = row.Cells["LyDo"].Value?.ToString();
                txtSoTien.Text = row.Cells["SoTien"].Value?.ToString();

                if (DateTime.TryParse(row.Cells["NgayThuong"].Value?.ToString(), out DateTime ngay))
                {
                    dtNgayThuong.Value = ngay;
                }
            }
        }
        private void btnFirst_Click(object sender, EventArgs e)
        {
            currentPage = 1;
            LoadDanhSachThuong();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                LoadDanhSachThuong();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                LoadDanhSachThuong();
            }
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            currentPage = totalPages;
            LoadDanhSachThuong();
        }

        private void btn_Reset_Click(object sender, EventArgs e)
        {
            txtMaThuong.Clear();
            txtMaNhanVien.Clear();
            txtLyDo.Clear();
            txtSoTien.Clear();
            dtNgayThuong.Value = DateTime.Now;
        }
    }
}
