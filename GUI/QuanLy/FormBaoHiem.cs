using System;
using System.Windows.Forms;
using System.Data;
using System.Text.RegularExpressions;
using MaterialSkin.Controls;

namespace QuanLyNhanSu
{
    public partial class FormBaoHiem : Form
    {
        private int currentPage = 1;
        private int pageSize = 20;
        private int totalRecords = 0;
        private int totalPages = 0;

        BaoHiemBus baoHiemBUS = new BaoHiemBus();
        NhanVienBUS nhanVienBUS = new NhanVienBUS();

        public FormBaoHiem()
        {
            InitializeComponent();
            this.btn_Them.Click += new System.EventHandler(this.btn_Them_Click);
            this.btn_Sua.Click += new System.EventHandler(this.btn_Sua_Click);
            this.btn_Xoa.Click += new System.EventHandler(this.btn_Xoa_Click);
            this.btn_TimKiem.Click += new System.EventHandler(this.btn_TimKiem_Click);
            this.dgvBH.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBH_CellContentClick);

            // Tải dữ liệu cho ComboBox và DataGridView khi người dùng nhấn nút Load
            LoadData(); // Tải danh sách nhân viên vào DataGridView

        }
        private void LoadDataBaoHiem()
        {
            DataTable allData = baoHiemBUS.GetAllBaoHiem(); // chỉ gọi 1 lần
            totalRecords = allData.Rows.Count;
            totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            int startRow = (currentPage - 1) * pageSize;
            DataTable pageData = allData.Clone();

            for (int i = startRow; i < startRow + pageSize && i < totalRecords; i++)
            {
                pageData.ImportRow(allData.Rows[i]);
            }

            dgvBH.AutoGenerateColumns = false;
            dgvBH.DataSource = pageData;

            // Gán lại tên các cột nếu chưa có
            if (dgvBH.Columns.Count == 0)
            {
                dgvBH.Columns.Add("MaBaoHiem", "Mã Bảo Hiểm");
                dgvBH.Columns.Add("TenBaoHiem", "Tên Bảo Hiểm");
                dgvBH.Columns.Add("MucDongBaoHiem", "Mức Đóng Bảo Hiểm");
                dgvBH.Columns.Add("NgayBatDau", "Ngày Bắt Đầu");
                dgvBH.Columns.Add("NgayKetThuc", "Ngày Kết Thúc");
                dgvBH.Columns.Add("TrangThai", "Trạng Thái");
                dgvBH.Columns.Add("MaNhanVien", "Mã nhân viên");
            }


            // Gán lại property name cho mỗi cột
            dgvBH.Columns["MaBaoHiem"].DataPropertyName = "MaBaoHiem";
            dgvBH.Columns["TenBaoHiem"].DataPropertyName = "TenBaoHiem";
            dgvBH.Columns["MucDongBaoHiem"].DataPropertyName = "MucDongBaoHiem";
            dgvBH.Columns["NgayBatDau"].DataPropertyName = "NgayBatDau";
            dgvBH.Columns["NgayKetThuc"].DataPropertyName = "NgayKetThuc";
            dgvBH.Columns["TrangThai"].DataPropertyName = "TrangThai";
            dgvBH.Columns["MaNhanVien"].DataPropertyName = "MaNhanVien";

            lblTrang.Text = $"Số trang: {currentPage} / {totalPages}";
        }

        public void LoadData()
        {
            // Tải dữ liệu cho ComboBox và DataGridView
            LoadDataBaoHiem(); // Tải danh sách chức vụ vào DataGridView
        }
        private void FormBaoHiem_Load(object sender, EventArgs e)
        {
            //LoadData();
        }
        //Không cho phép sửa mã
        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (dgvBH.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần cập nhật trong bảng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtMaBaoHiem.Text))
            {
                MessageBox.Show("Vui lòng chọn bảo hiểm cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!nhanVienBUS.IsMaNhanVienExists(txtMaNhanVien.Text.Trim()))
            {
                MessageBox.Show("Mã nhân viên không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!ValidateInput(out string error, false))
            {
                MessageBox.Show("Dữ liệu không hợp lệ:\n" + error, "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow selectedRow = dgvBH.SelectedRows[0];

            if (selectedRow.Cells["MaBaoHiem"].Value == null)
            {
                MessageBox.Show("Không thể lấy mã bảo hiểm từ dòng đã chọn!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string maCu = selectedRow.Cells["MaBaoHiem"].Value.ToString();
            string maMoi = txtMaBaoHiem.Text.Trim();

            if (maCu != maMoi && baoHiemBUS.IsMaBaoHiemExists(maMoi))
            {
                MessageBox.Show("Mã bảo hiểm mới đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            BaoHiemDTO bh = new BaoHiemDTO()
            {
                MaBaoHiem = maMoi,
                TenBaoHiem = txtTenBaoHiem.Text.Trim(),
                MucDongBaoHiem = Convert.ToDecimal(txtMucDongBaoHiem.Text),
                NgayBatDau = dtNgayBatDau.Value,
                NgayKetThuc = dtNgayKetThuc.Value,
                MaNhanVien = txtMaNhanVien.Text.Trim(),
                // TrangThai được tính tự động trong DTO, không cần set
            };

            bool success = baoHiemBUS.UpdateBaoHiem(bh, maCu);

            if (success)
            {
                MessageBox.Show("Cập nhật bảo hiểm thành công.");
                LoadData();
            }
            else
            {
                MessageBox.Show("Cập nhật bảo hiểm thất bại.");
            }
        }


        private void btn_Them_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out string error, true))
            {
                MessageBox.Show("Dữ liệu không hợp lệ:\n" + error, "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Kiểm tra mã bảo hiểm đã tồn tại trước khi thêm
            if (baoHiemBUS.IsMaBaoHiemExists(txtMaBaoHiem.Text.Trim()))
            {
                MessageBox.Show("Mã bảo hiểm đã tồn tại!");
                return;
            }
            if (!nhanVienBUS.IsMaNhanVienExists(txtMaNhanVien.Text.Trim()))
            {
                MessageBox.Show("Mã nhân viên không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Tự động xác định trạng thái
            string trangThai = dtNgayKetThuc.Value >= DateTime.Now ? "ConHan" : "HetHan";

            BaoHiemDTO bh = new BaoHiemDTO()
            {
                MaBaoHiem = txtMaBaoHiem.Text.Trim(),
                TenBaoHiem = txtTenBaoHiem.Text.Trim(),
                MucDongBaoHiem = Convert.ToDecimal(txtMucDongBaoHiem.Text),
                NgayBatDau = dtNgayBatDau.Value,
                NgayKetThuc = dtNgayKetThuc.Value,
                //TrangThai = trangThai,
                MaNhanVien = txtMaNhanVien.Text.Trim(), // ✅ Gán mã nhân viên được chọn
            };
            bool isAdded = baoHiemBUS.AddBaoHiem(bh);
            //if (baoHiemBUS.IsMaBaoHiemExists(bh.MaBaoHiem))
            //{
            //    MessageBox.Show("Mã bảo hiểm đã tồn tại!");
            //    return;
            //}
            if (isAdded)
            {
                MessageBox.Show("Thêm bảo hiểm thành công.");
                LoadData();
                //ClearForm();
            }
            else
            {
                MessageBox.Show("Thêm bảo hiểm thất bại.");
            }
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvBH.SelectedRows.Count > 0)
                {
                    string MaBaoHiem = dgvBH.SelectedRows[0].Cells["MaBaoHiem"].Value.ToString();
                    if (MessageBox.Show("Bạn có chắc muốn xóa bảo hiểm này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        bool isDeleted = baoHiemBUS.DeleteBaoHiem(MaBaoHiem);

                        if (isDeleted)
                        {
                            MessageBox.Show("Xóa bảo hiểm thành công.");
                            LoadData();
                        }
                        else
                        {
                            MessageBox.Show("Xóa bảo hiểm thất bại.");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn bảo hiểm cần xóa.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void dgvBH_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMaBaoHiem.Text = dgvBH.Rows[e.RowIndex].Cells["MaBaoHiem"].Value?.ToString() ?? "";
                txtTenBaoHiem.Text = dgvBH.Rows[e.RowIndex].Cells["TenBaoHiem"].Value?.ToString() ?? "";
                txtMucDongBaoHiem.Text = dgvBH.Rows[e.RowIndex].Cells["MucDongBaoHiem"].Value?.ToString() ?? "";
                dtNgayBatDau.Value = DBNull.Value.Equals(dgvBH.Rows[e.RowIndex].Cells["NgayBatDau"].Value) ? DateTime.Now : Convert.ToDateTime(dgvBH.Rows[e.RowIndex].Cells["NgayBatDau"].Value);
                dtNgayKetThuc.Value = DBNull.Value.Equals(dgvBH.Rows[e.RowIndex].Cells["NgayKetThuc"].Value) ? DateTime.Now : Convert.ToDateTime(dgvBH.Rows[e.RowIndex].Cells["NgayKetThuc"].Value);
                string trangThai = dgvBH.Rows[e.RowIndex].Cells["TrangThai"].Value?.ToString() ?? "";
                //radioConHan.Checked = trangThai == "ConHan";
                //radioHetHan.Checked = trangThai == "HetHan";
                txtMaNhanVien.Text = dgvBH.Rows[e.RowIndex].Cells["MaNhanVien"].Value?.ToString() ?? "";
            }
        }
        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            string keyword = materialTimKiem.Text.Trim();
            dgvBH.DataSource = baoHiemBUS.SearchBaoHiem(keyword);
        }

        private bool ValidateInput(out string errorMessage, bool isAddMode = true)
        {
            errorMessage = "";

            string patternMa = @"^[\p{L}0-9\s]{1,50}$";
            if (!Regex.IsMatch(txtMaBaoHiem.Text.Trim(), patternMa))
                errorMessage += "- Mã bảo hiểm không hợp lệ (không quá 50 ký tự, không chứa ký tự đặc biệt).\n";

            string input = txtTenBaoHiem.Text.Trim();
            Regex regex = new Regex(@"^[\p{L}\s]{1,50}$");
            if (string.IsNullOrEmpty(input) || !regex.IsMatch(input))
                errorMessage += "- Tên bảo hiểm không hợp lệ (chỉ chứa chữ cái, tối đa 50 ký tự).\n";

            if (!decimal.TryParse(txtMucDongBaoHiem.Text.Trim(), out decimal mucDong))
                errorMessage += "- Mức đóng bảo hiểm phải là số hợp lệ.\n";
            else if (mucDong < 0 || mucDong > 999999999999.999m)
                errorMessage += "- Mức đóng bảo hiểm vượt quá giới hạn decimal(18,3).\n";

            if (dtNgayBatDau.Value > dtNgayKetThuc.Value)
                errorMessage += "- Ngày bắt đầu phải nhỏ hơn hoặc bằng ngày kết thúc.\n";

            // Kiểm tra trùng mã chỉ khi thêm mới
            if (isAddMode && baoHiemBUS.IsMaBaoHiemExists(txtMaBaoHiem.Text.Trim()))
                errorMessage += "- Mã bảo hiểm đã tồn tại. Vui lòng nhập mã khác.\n";

            return string.IsNullOrEmpty(errorMessage);
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            currentPage = 1;
            LoadDataBaoHiem();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                LoadDataBaoHiem();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                LoadDataBaoHiem();
            }
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            currentPage = totalPages;
            LoadDataBaoHiem();
        }

        private void btn_Reset_Click_1(object sender, EventArgs e)
        {
            txtMaBaoHiem.Clear();
            txtTenBaoHiem.Clear();
            txtMucDongBaoHiem.Clear();
            // radioConHan.Checked = true;
            dtNgayBatDau.Value = DateTime.Now;
            dtNgayKetThuc.Value = DateTime.Now;
            txtMaNhanVien.Clear();
        }
    }
}
