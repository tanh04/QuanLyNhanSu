using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;
using MaterialSkin.Controls;
using System.Drawing.Drawing2D;

namespace QuanLyNhanSu
{
    public partial class FormPhongBan : Form
    {
        private int currentPage = 1;
        private int pageSize = 20;
        private int totalRecords = 0;
        private int totalPages = 0;
        private PhongBanBus phongBanBUS = new PhongBanBus(); // Đổi từ ChucVuBUS sang PhongBanBUS

        public FormPhongBan()
        {
            InitializeComponent();
            this.btn_Them.Click += new System.EventHandler(this.btn_Them_Click_1);
            this.btn_Sua.Click += new System.EventHandler(this.btn_Sua_Click);
            this.btn_Xoa.Click += new System.EventHandler(this.btn_Xoa_Click);
            this.btn_TimKiem.Click += new System.EventHandler(this.btn_TimKiem_Click);
            this.btn_Reset.Click += new System.EventHandler(this.btn_Reset_Click);
            this.dgvPB.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPB_CellContentClick);

            // Tải dữ liệu cho ComboBox và DataGridView khi người dùng nhấn nút Load
            LoadData(); // Tải danh sách phòng ban vào DataGridView
        }
        public void LoadData()
        {
            // Tải dữ liệu cho ComboBox và DataGridView
            LoadDataPhongBan(); // Tải danh sách phòng ban vào DataGridView
        }

        private void LoadDataPhongBan()
        {
            DataTable allData = phongBanBUS.GetAllPhongBan(); // chỉ gọi 1 lần
            totalRecords = allData.Rows.Count;
            totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            int startRow = (currentPage - 1) * pageSize;
            DataTable pageData = allData.Clone();

            for (int i = startRow; i < startRow + pageSize && i < totalRecords; i++)
            {
                pageData.ImportRow(allData.Rows[i]);
            }


            dgvPB.AutoGenerateColumns = false;
            dgvPB.DataSource = pageData;

            // Đảm bảo rằng các cột đã được thêm vào với đúng tên cột
            if (dgvPB.Columns.Count == 0)
            {
                dgvPB.Columns.Add("MaPhongBan", "Mã Phòng Ban");
                dgvPB.Columns.Add("TenPhongBan", "Tên Phòng Ban");
            }
            // Đảm bảo cột trong DataGridView tương ứng với cột trong cơ sở dữ liệu
            dgvPB.Columns["MaPhongBan"].DataPropertyName = "MaPhongBan";
            dgvPB.Columns["TenPhongBan"].DataPropertyName = "TenPhongBan";

            lblTrang.Text = $"Số trang: {currentPage} / {totalPages}";

        }
        private void FormPhongBan_Load(object sender, EventArgs e)
        {
            //LoadData();
        }

        private void btn_Load_Click(object sender, EventArgs e)
        {
            // Tải dữ liệu cho ComboBox và DataGridView khi người dùng nhấn nút Load
            LoadData(); // Tải danh sách phòng ban vào DataGridView
        }

        private void btn_Them_Click_1(object sender, EventArgs e)
        {
            if (!ValidateInput(out string error, true))
            {
                MessageBox.Show("Dữ liệu không hợp lệ:\n" + error, "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Kiểm tra mã bảo hiểm đã tồn tại trước khi thêm
            if (phongBanBUS.IsMaPhongBanExists(txtMaPhongBan.Text.Trim()))
            {
                MessageBox.Show("Mã phòng ban đã tồn tại!");
                return;
            }

            PhongBanDTO newPhongBan = new PhongBanDTO
            {
                MaPhongBan = txtMaPhongBan.Text,
                TenPhongBan = txtTenPhongBan.Text
            };

            PhongBanDAO phongBanDAO = new PhongBanDAO();
            bool isAdded = phongBanBUS.AddPhongBan(newPhongBan);

            if (isAdded)
            {
                MessageBox.Show("Thêm phòng ban thành công.");
                LoadData();
                //ClearForm();
            }
            else
            {
                MessageBox.Show("Thêm phòng ban thất bại.");
            }
        }
        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaPhongBan.Text))
            {
                MessageBox.Show("Vui lòng chọn phòng ban cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput(out string error, false))
            {
                MessageBox.Show("Dữ liệu không hợp lệ:\n" + error, "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy mã gốc từ dòng đang chọn
            string maCu = dgvPB.SelectedRows[0].Cells["MaPhongBan"].Value.ToString();

            string maMoi = txtMaPhongBan.Text.Trim();

            // Nếu người dùng đổi mã, kiểm tra xem mã mới có bị trùng không
            if (maCu != maMoi && phongBanBUS.IsMaPhongBanExists(maMoi))
            {
                MessageBox.Show("Mã phòng ban mới đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // Tạo đối tượng PhongBanDTO với dữ liệu từ form
            PhongBanDTO pb = new PhongBanDTO()
            {
                MaPhongBan = txtMaPhongBan.Text,
                TenPhongBan = txtTenPhongBan.Text,
            };

            bool success = phongBanBUS.UpdatePhongBan(pb, maCu); // Truyền cả mã cũ để cập nhật

            if (success)
            {
                MessageBox.Show("Cập nhật phòng ban thành công.");
                LoadData();
            }
            else
            {
                MessageBox.Show("Cập nhật phòng ban thất bại.");
            }

        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem có dòng nào được chọn trong DataGridView không
                if (dgvPB.SelectedRows.Count > 0)
                {
                    // Lấy mã phòng ban từ dòng đã chọn
                    string MaPhongBan = dgvPB.SelectedRows[0].Cells["MaPhongBan"].Value.ToString();

                    // Xác nhận với người dùng trước khi xóa
                    DialogResult dialogResult = MessageBox.Show("Bạn có chắc chắn muốn xóa phòng ban này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (dialogResult == DialogResult.Yes)
                    {
                        // Gọi phương thức xóa phòng ban từ BUS (hoặc DAO)
                        bool success = phongBanBUS.DeletePhongBan(MaPhongBan);

                        // Kiểm tra kết quả xóa
                        if (success)
                        {
                            MessageBox.Show("Xóa phòng ban thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();  // Tải lại dữ liệu sau khi xóa
                        }
                        else
                        {
                            MessageBox.Show("Xóa phòng ban thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message);
            }
        }

        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            string keyword = materialTimKiem.Text.Trim(); // Lấy từ khóa tìm kiếm
                                                     // Kiểm tra ràng buộc chuỗi tìm kiếm
            string pattern = @"^[a-zA-Z0-9\s]{1,50}$";
            if (!System.Text.RegularExpressions.Regex.IsMatch(keyword, pattern))
            {
                MessageBox.Show("Từ khóa tìm kiếm không hợp lệ (không quá 50 ký tự, không chứa ký tự đặc biệt).",
                                "Lỗi tìm kiếm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Tìm kiếm phòng ban

            if (!string.IsNullOrEmpty(keyword))
            {
                // Gọi phương thức tìm kiếm trong BUS và nhận dữ liệu tìm được
                DataTable result = phongBanBUS.SearchPhongBan(keyword);

                // Hiển thị kết quả tìm kiếm trong DataGridView
                dgvPB.DataSource = result;
            }
            else
            {
                // Nếu không có từ khóa tìm kiếm, tải lại dữ liệu
                LoadData();
            }
        }

        private void btn_Reset_Click(object sender, EventArgs e)
        {
            // Làm trống các TextBox
            txtMaPhongBan.Clear();
            txtTenPhongBan.Clear();
        }

        private void dgvPB_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra nếu người dùng đã nhấp vào một ô hợp lệ (không phải header hoặc cột ngoài phạm vi)
            if (e.RowIndex >= 0)
            {
                // Lấy thông tin dòng hiện tại từ DataGridView
                DataGridViewRow row = dgvPB.Rows[e.RowIndex];

                // Hiển thị dữ liệu vào các TextBox
                txtMaPhongBan.Text = row.Cells["MaPhongBan"].Value.ToString();
                txtTenPhongBan.Text = row.Cells["TenPhongBan"].Value.ToString();
            }
        }

        private bool ValidateInput(out string errorMessage, bool isAddMode = true)
        {
            errorMessage = "";

            string patternMa = @"^[\p{L}0-9\s]{1,50}$";
            if (!Regex.IsMatch(txtMaPhongBan.Text.Trim(), patternMa))
                errorMessage += "- Mã phòng ban không hợp lệ (không quá 50 ký tự, không chứa ký tự đặc biệt).\n";

            string input = txtTenPhongBan.Text.Trim();
            Regex regex = new Regex(@"^[\p{L}\s]{1,50}$");
            if (string.IsNullOrEmpty(input) || !regex.IsMatch(input))
                errorMessage += "- Tên phòng ban hợp lệ (chỉ chứa chữ cái, tối đa 50 ký tự).\n";
        
            // Kiểm tra trùng mã chỉ khi thêm mới
            if (isAddMode && phongBanBUS.IsMaPhongBanExists(txtMaPhongBan.Text.Trim()))
                errorMessage += "- Mã bảo hiểm đã tồn tại. Vui lòng nhập mã khác.\n";

            return string.IsNullOrEmpty(errorMessage);
        }
        private void btnFirst_Click(object sender, EventArgs e)
        {
            currentPage = 1;
            LoadDataPhongBan();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                LoadDataPhongBan();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                LoadDataPhongBan();
            }
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            currentPage = totalPages;
            LoadDataPhongBan();
        }

    }
}
