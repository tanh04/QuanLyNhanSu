using System;
using System.Data;
using System.Drawing.Drawing2D;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using MaterialSkin.Controls;

namespace QuanLyNhanSu
{
    public partial class FormHopDong : Form
    {

        private int currentPage = 1;
        private int pageSize = 20;
        private int totalRecords = 0;
        private int totalPages = 0;
        private HopDongBus hopDongBUS = new HopDongBus();
        NhanVienBUS nhanVienBUS = new NhanVienBUS();

        public FormHopDong()
        {
            InitializeComponent();
            this.btn_Them.Click += new System.EventHandler(this.btn_Them_Click);
            this.btn_Sua.Click += new System.EventHandler(this.btn_Sua_Click);
            this.btn_Xoa.Click += new System.EventHandler(this.btn_Xoa_Click);
            this.btn_TimKiem.Click += new System.EventHandler(this.btn_TimKiem_Click);
            this.btn_Reset.Click += new System.EventHandler(this.btn_Reset_Click);
            this.dgvHD.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHD_CellContentClick);

            // Tải dữ liệu cho ComboBox và DataGridView khi người dùng nhấn nút Load
            LoadData(); // Tải danh sách nhân viên vào DataGridView
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out string error, true))
            {
                MessageBox.Show("Dữ liệu không hợp lệ:\n" + error, "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Kiểm tra mã bảo hiểm đã tồn tại trước khi thêm
            if (hopDongBUS.IsMaHopDongExists(txtMaHopDong.Text.Trim()))
            {
                MessageBox.Show("Mã bảo hiểm đã tồn tại!");
                return;
            }
            if (hopDongBUS.IsNhanVienDaCoHopDong(txtMaNhanVien.Text.Trim()))
            {
                MessageBox.Show("Nhân viên này đã có hợp đồng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!nhanVienBUS.IsMaNhanVienExists(txtMaNhanVien.Text.Trim()))
            {
                MessageBox.Show("Mã nhân viên không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            HopDongDTO hd = new HopDongDTO()
            {
                MaHopDong = txtMaHopDong.Text.Trim(),
                TenHopDong = txtTenHopDong.Text.Trim(),
                LuongCoBan = Convert.ToDecimal(txtLuongCoBan.Text),
                PhuCap = Convert.ToDecimal(txtPhuCap.Text),
                MaNhanVien = txtMaNhanVien.Text.Trim()
            };
            bool isAdded = hopDongBUS.AddHopDong(hd);
            if (isAdded)
            {
                MessageBox.Show("Thêm hợp đồng thành công.");
                LoadData();
                //ClearForm();
            }
            else
            {
                MessageBox.Show("Thêm hợp đồng thất bại.");
            }
        }

        private void LoadDataHopDong()
        {
            DataTable allData = hopDongBUS.GetAllHopDong(); // chỉ gọi 1 lần
            totalRecords = allData.Rows.Count;
            totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            int startRow = (currentPage - 1) * pageSize;
            DataTable pageData = allData.Clone();

            for (int i = startRow; i < startRow + pageSize && i < totalRecords; i++)
            {
                pageData.ImportRow(allData.Rows[i]);
            }

            // Tắt tự động tạo cột
            dgvHD.AutoGenerateColumns = false;
            dgvHD.DataSource = pageData;
            // Gán dữ liệu vào DataGridView
            // Đảm bảo rằng các cột đã được thêm vào với đúng tên cột
            if (dgvHD.Columns.Count == 0)
            {
                dgvHD.Columns.Add("MaHopDong", "Mã Hợp Đồng");
                dgvHD.Columns.Add("TenHopDong", "Tên Hợp Đồng");
                dgvHD.Columns.Add("LuongCoBan", "Lương Cơ Bản");
                dgvHD.Columns.Add("PhuCap", "Phụ Cấp");
                dgvHD.Columns.Add("MaNhanVien", "Mã nhân viên");
            }
            // Đảm bảo cột trong DataGridView tương ứng với cột trong cơ sở dữ liệu
            dgvHD.Columns["MaHopDong"].DataPropertyName = "MaHopDong";
            dgvHD.Columns["TenHopDong"].DataPropertyName = "TenHopDong";
            dgvHD.Columns["LuongCoBan"].DataPropertyName = "LuongCoBan";
            dgvHD.Columns["PhuCap"].DataPropertyName = "PhuCap";
            dgvHD.Columns["MaNhanVien"].DataPropertyName = "MaNhanVien";

            lblTrang.Text = $"Số trang: {currentPage} / {totalPages}";

        }

        private void FormHopDong_Load(object sender, EventArgs e)
        {
            //LoadData();
        }

        private void LoadData()
        {
            // Tải dữ liệu cho ComboBox và DataGridView
            LoadDataHopDong(); // Tải danh sách chức vụ vào DataGridView
        }
        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaHopDong.Text))
            {
                MessageBox.Show("Vui lòng chọn hợp đồng cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput(out string error, false))
            {
                MessageBox.Show("Dữ liệu không hợp lệ:\n" + error, "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!nhanVienBUS.IsMaNhanVienExists(txtMaNhanVien.Text.Trim()))
            {
                MessageBox.Show("Mã nhân viên không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string maMoiNV = txtMaNhanVien.Text.Trim();
            string maCuNV = dgvHD.SelectedRows[0].Cells["MaNhanVien"].Value.ToString();

            if (maCuNV != maMoiNV && hopDongBUS.IsNhanVienDaCoHopDong(maMoiNV))
            {
                MessageBox.Show("Nhân viên này đã có hợp đồng khác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            if (dgvHD.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn hợp đồng cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Lấy mã gốc từ dòng đang chọn
            string maCu = dgvHD.SelectedRows[0].Cells["MaHopDong"].Value.ToString();
            string maMoi = txtMaHopDong.Text.Trim();

            // Nếu người dùng đổi mã, kiểm tra xem mã mới có bị trùng không
            if (maCu != maMoi && hopDongBUS.IsMaHopDongExists(maMoi)) // ✅ đúng

            {
                MessageBox.Show("Mã bảo hiểm mới đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            HopDongDTO hd = new HopDongDTO()
            {
                MaHopDong = txtMaHopDong.Text.Trim(),
                TenHopDong = txtTenHopDong.Text.Trim(),
                LuongCoBan = Convert.ToDecimal(txtLuongCoBan.Text),
                PhuCap = Convert.ToDecimal(txtPhuCap.Text),
                MaNhanVien = txtMaNhanVien.Text.Trim()
            };

            bool success = hopDongBUS.UpdateHopDong(hd, maCu); // Truyền cả mã cũ để cập nhật

            if (success)
            {
                MessageBox.Show("Cập nhật hợp đồng thành công.");
                LoadData();
            }
            else
            {
                MessageBox.Show("Cập nhật hợp đồng thất bại.");
            }

        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (dgvHD.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn hợp đồng cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maHopDong = dgvHD.SelectedRows[0].Cells["MaHopDong"].Value.ToString();

            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa hợp đồng này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                if (hopDongBUS.DeleteHopDong(maHopDong))
                {
                    MessageBox.Show("Xóa hợp đồng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Xóa hợp đồng thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            string keyword = materialTimKiem.Text.Trim();
            // Kiểm tra ràng buộc chuỗi tìm kiếm
            string pattern = @"^[a-zA-Z0-9\s]{1,50}$";
            if (!System.Text.RegularExpressions.Regex.IsMatch(keyword, pattern))
            {
                MessageBox.Show("Từ khóa tìm kiếm không hợp lệ (không quá 50 ký tự, không chứa ký tự đặc biệt).",
                                "Lỗi tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Tìm kiếm hợp đồng
            dgvHD.DataSource = hopDongBUS.SearchHopDong(keyword);
        }
        private void dgvHD_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvHD.Rows[e.RowIndex];

                txtMaHopDong.Text = row.Cells["MaHopDong"].Value?.ToString() ?? "";
                txtTenHopDong.Text = row.Cells["TenHopDong"].Value?.ToString() ?? "";
                txtLuongCoBan.Text = row.Cells["LuongCoBan"].Value?.ToString() ?? "";
                txtPhuCap.Text = row.Cells["PhuCap"].Value?.ToString() ?? "";
                txtMaNhanVien.Text = row.Cells["MaNhanVien"].Value?.ToString() ?? "";
            }
        }


        private void btn_Reset_Click(object sender, EventArgs e)
        {
            // Làm trống các TextBox
            txtMaHopDong.Clear();
            txtTenHopDong.Clear();
            txtLuongCoBan.Clear();
            txtPhuCap.Clear();
            txtMaNhanVien.Clear();
        }

        private bool ValidateInput(out string errorMessage, bool isAddMode = true)
        {
            errorMessage = "";

            string patternMa = @"^[\p{L}0-9\s]{1,50}$";
            if (!Regex.IsMatch(txtMaHopDong.Text.Trim(), patternMa))
                errorMessage += "- Mã hợp đồng không hợp lệ (không quá 50 ký tự, không chứa ký tự đặc biệt).\n";

            string input = txtTenHopDong.Text.Trim();
            Regex regex = new Regex(@"^[\p{L}\s]{1,50}$");
            if (string.IsNullOrEmpty(input) || !regex.IsMatch(input))
                errorMessage += "- Tên hợp đồng không hợp lệ (chỉ chứa chữ cái, tối đa 50 ký tự).\n";

            if (!decimal.TryParse(txtLuongCoBan.Text.Trim(), out decimal luongCoBan))
                errorMessage += "- Lương cơ bản phải là số hợp lệ.\n";
            else if (luongCoBan < 0 || luongCoBan > 999999999999.999m)
                errorMessage += "- Lương cơ bản vượt quá giới hạn decimal(18,3).\n";
            if (!decimal.TryParse(txtPhuCap.Text.Trim(), out decimal phuCap))
                errorMessage += "- Phụ cấp phải là số hợp lệ.\n";
            else if (phuCap < 0 || phuCap > 999999999999.999m)
                errorMessage += "- Phụ cấp vượt quá giới hạn decimal(18,3).\n";

            // Kiểm tra trùng mã chỉ khi thêm mới
            if (isAddMode && hopDongBUS.IsMaHopDongExists(txtMaHopDong.Text.Trim()))
                errorMessage += "- Mã hợp đồng đã tồn tại. Vui lòng nhập mã khác.\n";

            return string.IsNullOrEmpty(errorMessage);
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            currentPage = 1;
            LoadDataHopDong();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                LoadDataHopDong();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                LoadDataHopDong();
            }
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            currentPage = totalPages;
            LoadDataHopDong();
        }


    }
}
