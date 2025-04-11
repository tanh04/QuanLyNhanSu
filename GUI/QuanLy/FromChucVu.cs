using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;
using MaterialSkin.Controls;

namespace QuanLyNhanSu
{
    public partial class FormChucVu : Form
    {
        private int currentPage = 1;
        private int pageSize = 20;
        private int totalRecords = 0;
        private int totalPages = 0;
        private ChucVuBus chucVuBUS = new ChucVuBus(); // Đổi từ TrinhDoBUS sang ChucVuBUS

        public FormChucVu()
        {
            InitializeComponent();
            this.btn_Sua.Click += new System.EventHandler(this.btn_Sua_Click);
            this.btn_Xoa.Click += new System.EventHandler(this.btn_Xoa_Click);
            this.btn_Them.Click += new System.EventHandler(this.btn_Them_Click);
            this.btn_TimKiem.Click += new System.EventHandler(this.btn_TimKiem_Click);
            this.btn_Reset.Click += new System.EventHandler(this.btn_Reset_Click);
            this.dgvCV.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCV_CellContentClick);

            // Tải dữ liệu cho ComboBox và DataGridView khi người dùng nhấn nút Load
            LoadData(); // Tải danh sách nhân viên vào DataGridView
        }

        private void LoadDataChucVu()
        {
            DataTable allData = chucVuBUS.GetAllChucVu(); // chỉ gọi 1 lần
            totalRecords = allData.Rows.Count;
            totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            int startRow = (currentPage - 1) * pageSize;
            DataTable pageData = allData.Clone();

            for (int i = startRow; i < startRow + pageSize && i < totalRecords; i++)
            {
                pageData.ImportRow(allData.Rows[i]);
            }

            dgvCV.AutoGenerateColumns = false;
            dgvCV.DataSource = pageData;


            // Đảm bảo rằng các cột đã được thêm vào với đúng tên cột
            if (dgvCV.Columns.Count == 0)
            {
                dgvCV.Columns.Add("MaChucVu", "Mã Chức Vụ");
                dgvCV.Columns.Add("TenChucVu", "Tên Chức Vụ");
            }
            // Đảm bảo cột trong DataGridView tương ứng với cột trong cơ sở dữ liệu
            dgvCV.Columns["MaChucVu"].DataPropertyName = "MaChucVu";
            dgvCV.Columns["TenChucVu"].DataPropertyName = "TenChucVu";

            lblTrang.Text = $"Số trang: {currentPage} / {totalPages}";
        }
        public void LoadData()
        {
            // Tải dữ liệu cho ComboBox và DataGridView
            LoadDataChucVu(); // Tải danh sách chức vụ vào DataGridView
        }

        private void FormChucVu_Load(object sender, EventArgs e)
        {
            //LoadData();
        } 

        private void btn_Them_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out string error, true))
            {
                MessageBox.Show("Dữ liệu không hợp lệ:\n" + error, "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Kiểm tra mã bảo hiểm đã tồn tại trước khi thêm
            if (chucVuBUS.IsMaChucVuExists(txtMaChucVu.Text.Trim()))
            {
                MessageBox.Show("Mã chức vụ đã tồn tại!");
                return;
            }

            ChucVuDTO newChucVu = new ChucVuDTO
            {
                MaChucVu = txtMaChucVu.Text,
                TenChucVu = txtTenChucVu.Text
            };

            ChucVuDAO chucVuDAO = new ChucVuDAO();
            bool isAdded = chucVuBUS.AddChucVu(newChucVu);

            if (isAdded)
            {
                MessageBox.Show("Thêm chức vụ thành công.");
                LoadData(); // Hàm này sẽ làm mới danh sách dữ liệu sau khi thêm
            }
            else
            {
                MessageBox.Show("Thêm chức vụ thất bại.");
            }
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaChucVu.Text))
            {
                MessageBox.Show("Vui lòng chọn chức vụ cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput(out string error, false))
            {
                MessageBox.Show("Dữ liệu không hợp lệ:\n" + error, "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maCu = dgvCV.SelectedRows[0].Cells["MaChucVu"].Value.ToString();
            string maMoi = txtMaChucVu.Text.Trim();

            if (maCu != maMoi && chucVuBUS.IsMaChucVuExists(maMoi))
            {
                MessageBox.Show("Mã chức vụ mới đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Đặt tên biến là cv (chức vụ) thay vì nv (nhân viên)
            ChucVuDTO cv = new ChucVuDTO()
            {
                MaChucVu = txtMaChucVu.Text,
                TenChucVu = txtTenChucVu.Text,
            };

            bool success = chucVuBUS.UpdateChucVu(cv, maCu);

            if (success)
            {
                MessageBox.Show("Cập nhật chức vụ thành công!");
                LoadData();
            }
            else
            {
                MessageBox.Show("Không thể cập nhật chức vụ. Kiểm tra lại dữ liệu.");
            }
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem có dòng nào được chọn trong DataGridView không
                if (dgvCV.SelectedRows.Count > 0)
                {
                    // Lấy mã nhân viên từ dòng đã chọn
                    string MaChucVu = dgvCV.SelectedRows[0].Cells["MaChucVu"].Value.ToString();

                    // Xác nhận với người dùng trước khi xóa
                    DialogResult dialogResult = MessageBox.Show("Bạn có chắc chắn muốn xóa chức vụ này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (dialogResult == DialogResult.Yes)
                    {
                        // Gọi phương thức xóa nhân viên từ BUS (hoặc DAO)
                        bool success = chucVuBUS.DeleteChucVu(MaChucVu);

                        // Kiểm tra kết quả xóa
                        if (success)
                        {
                            MessageBox.Show("Xóa chức vụ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData();  // Tải lại dữ liệu sau khi xóa
                        }
                        else
                        {
                            MessageBox.Show("Xóa chức vụ thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            // Tìm kiếm hợp đồng

            if (!string.IsNullOrEmpty(keyword))
            {
                // Gọi phương thức tìm kiếm trong BUS và nhận dữ liệu tìm được
                DataTable result = chucVuBUS.SearchChucVu(keyword);

                // Hiển thị kết quả tìm kiếm trong DataGridView
                dgvCV.DataSource = result;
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
            txtMaChucVu.Clear();
            txtTenChucVu.Clear();
        }

        private void dgvCV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra nếu người dùng đã nhấp vào một ô hợp lệ (không phải header hoặc cột ngoài phạm vi)
            if (e.RowIndex >= 0)
            {
                // Lấy thông tin dòng hiện tại từ DataGridView
                DataGridViewRow row = dgvCV.Rows[e.RowIndex];

                // Hiển thị dữ liệu vào các TextBox
                txtMaChucVu.Text = row.Cells["MaChucVu"].Value.ToString();
                txtTenChucVu.Text = row.Cells["TenChucVu"].Value.ToString();
            }
        }

        private bool ValidateInput(out string errorMessage, bool isAddMode = true)
        {
            errorMessage = "";

            string patternMa = @"^[\p{L}0-9\s]{1,50}$";
            if (!Regex.IsMatch(txtMaChucVu.Text.Trim(), patternMa))
                errorMessage += "- Mã chức vụ không hợp lệ (không quá 50 ký tự, không chứa ký tự đặc biệt).\n";

            string input = txtTenChucVu.Text.Trim();
            Regex regex = new Regex(@"^[\p{L}\s]{1,50}$");
            if (string.IsNullOrEmpty(input) || !regex.IsMatch(input))
                errorMessage += "- Tên chức vụ không hợp lệ (chỉ chứa chữ cái, tối đa 50 ký tự).\n";
            return string.IsNullOrEmpty(errorMessage);
        }
        private void btnFirst_Click(object sender, EventArgs e)
        {
            currentPage = 1;
            LoadDataChucVu();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                LoadDataChucVu();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                LoadDataChucVu();
            }
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            currentPage = totalPages;
            LoadDataChucVu();
        }


    }
}
