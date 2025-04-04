using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace QuanLyNhanSu
{
    public partial class FormChucVu : Form
    {
        private chucVuBus chucVuBUS = new chucVuBus(); // Đổi từ TrinhDoBUS sang ChucVuBUS

        public FormChucVu()
        {
            InitializeComponent();
            this.btn_Sua.Click += new System.EventHandler(this.btn_Sua_Click);
            this.btn_Xoa.Click += new System.EventHandler(this.btn_Xoa_Click);
            this.btn_TimKiem.Click += new System.EventHandler(this.btn_TimKiem_Click);
            this.btn_Reset.Click += new System.EventHandler(this.btn_Reset_Click);
            this.dgvCV.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCV_CellContentClick);

            // Tải dữ liệu cho ComboBox và DataGridView khi người dùng nhấn nút Load
            LoadData(); // Tải danh sách nhân viên vào DataGridView
        }

        private void LoadDataChucVu()
        {
            // Lấy dữ liệu từ BUS (Chức vụ)
            DataTable result = chucVuBUS.GetAllChucVu(); // Giả sử bạn đã cập nhật phương thức này trong BUS

            // Tắt tự động tạo cột
            dgvCV.AutoGenerateColumns = false;

            // Gán dữ liệu vào DataGridView
            dgvCV.DataSource = result;

            // Đảm bảo cột trong DataGridView tương ứng với cột trong cơ sở dữ liệu
            dgvCV.Columns["MaChucVu"].DataPropertyName = "MaChucVu";
            dgvCV.Columns["TenChucVu"].DataPropertyName = "TenChucVu";

            // Đảm bảo rằng các cột đã được thêm vào với đúng tên cột
            if (dgvCV.Columns.Count == 0)
            {
                dgvCV.Columns.Add("MaChucVu", "Mã Chức Vụ");
                dgvCV.Columns.Add("TenChucVu", "Tên Chức Vụ");
            }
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

        private void btn_Load_Click(object sender, EventArgs e)
        {
            // Tải dữ liệu cho ComboBox và DataGridView khi người dùng nhấn nút Load
            LoadData(); // Tải danh sách nhân viên vào DataGridView
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            ChucVuDTO newChucVu = new ChucVuDTO
            {
                MaChucVu = txtMaChucVu.Text,
                TenChucVu = txtTenChucVu.Text
            };

            ChucVuDAO chucVuDAO = new ChucVuDAO();
            bool isAdded = chucVuDAO.AddChucVu(newChucVu);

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
            try
            {
                // Kiểm tra nếu mã nhân viên trống
                if (string.IsNullOrEmpty(txtMaChucVu.Text))
                {
                    MessageBox.Show("Vui lòng chọn chức vụ cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Tạo đối tượng NhanVienDTO với dữ liệu từ form
                ChucVuDTO nv = new ChucVuDTO()
                {
                    MaChucVu = txtMaChucVu.Text,
                    TenChucVu = txtTenChucVu.Text,
                };

                // Gọi phương thức cập nhật nhân viên từ BUS
                bool success = chucVuBUS.UpdateChucVu(nv);

                if (success)
                {
                    MessageBox.Show("Cập nhật chức vụ thành công!");
                    LoadData();  // Tải lại danh sách nhân viên
                }
                else
                {
                    MessageBox.Show("Không thể cập nhật chức vụ. Kiểm tra lại dữ liệu.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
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
            string keyword = txtTimKiem.Text.Trim(); // Lấy từ khóa tìm kiếm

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
    }
}
