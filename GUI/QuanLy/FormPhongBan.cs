using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace QuanLyNhanSu
{
    public partial class FormPhongBan : Form
    {
        private PhongBanBus phongBanBUS = new PhongBanBus(); // Đổi từ ChucVuBUS sang PhongBanBUS

        public FormPhongBan()
        {
            InitializeComponent();
            this.btn_Sua.Click += new System.EventHandler(this.btn_Sua_Click);
            this.btn_Xoa.Click += new System.EventHandler(this.btn_Xoa_Click);
            this.btn_TimKiem.Click += new System.EventHandler(this.btn_TimKiem_Click);
            this.btn_Reset.Click += new System.EventHandler(this.btn_Reset_Click);
            this.dgvPB.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPB_CellContentClick);

            // Tải dữ liệu cho ComboBox và DataGridView khi người dùng nhấn nút Load
            LoadData(); // Tải danh sách phòng ban vào DataGridView
        }

        private void LoadDataPhongBan()
        {
            // Lấy dữ liệu từ BUS (Phòng Ban)
            DataTable result = phongBanBUS.GetAllPhongBan(); // Giả sử bạn đã cập nhật phương thức này trong BUS

            // Tắt tự động tạo cột
            dgvPB.AutoGenerateColumns = false;

            // Gán dữ liệu vào DataGridView
            dgvPB.DataSource = result;

            // Đảm bảo cột trong DataGridView tương ứng với cột trong cơ sở dữ liệu
            dgvPB.Columns["MaPhongBan"].DataPropertyName = "MaPhongBan";
            dgvPB.Columns["TenPhongBan"].DataPropertyName = "TenPhongBan";

            // Đảm bảo rằng các cột đã được thêm vào với đúng tên cột
            if (dgvPB.Columns.Count == 0)
            {
                dgvPB.Columns.Add("MaPhongBan", "Mã Phòng Ban");
                dgvPB.Columns.Add("TenPhongBan", "Tên Phòng Ban");
            }
        }

        public void LoadData()
        {
            // Tải dữ liệu cho ComboBox và DataGridView
            LoadDataPhongBan(); // Tải danh sách phòng ban vào DataGridView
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

        private void btn_Them_Click(object sender, EventArgs e)
        {
            PhongBanDTO newPhongBan = new PhongBanDTO
            {
                MaPhongBan = txtMaPhongBan.Text,
                TenPhongBan = txtTenPhongBan.Text
            };

            PhongBanDAO phongBanDAO = new PhongBanDAO();
            bool isAdded = phongBanDAO.AddPhongBan(newPhongBan);

            if (isAdded)
            {
                MessageBox.Show("Thêm phòng ban thành công.");
                LoadData(); // Hàm này sẽ làm mới danh sách dữ liệu sau khi thêm
            }
            else
            {
                MessageBox.Show("Thêm phòng ban thất bại.");
            }
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra nếu mã phòng ban trống
                if (string.IsNullOrEmpty(txtMaPhongBan.Text))
                {
                    MessageBox.Show("Vui lòng chọn phòng ban cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Tạo đối tượng PhongBanDTO với dữ liệu từ form
                PhongBanDTO pb = new PhongBanDTO()
                {
                    MaPhongBan = txtMaPhongBan.Text,
                    TenPhongBan = txtTenPhongBan.Text,
                };

                // Gọi phương thức cập nhật phòng ban từ BUS
                bool success = phongBanBUS.UpdatePhongBan(pb);

                if (success)
                {
                    MessageBox.Show("Cập nhật phòng ban thành công!");
                    LoadData();  // Tải lại danh sách phòng ban
                }
                else
                {
                    MessageBox.Show("Không thể cập nhật phòng ban. Kiểm tra lại dữ liệu.");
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
            string keyword = txtTimKiem.Text.Trim(); // Lấy từ khóa tìm kiếm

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
    }
}
