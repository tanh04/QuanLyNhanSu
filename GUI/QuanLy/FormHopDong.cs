using System;
using System.Data;
using System.Windows.Forms;

namespace QuanLyNhanSu
{
    public partial class FormHopDong : Form
    {
        private HopDongBus hopDongBUS = new HopDongBus();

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
            if (string.IsNullOrWhiteSpace(txtMaHopDong.Text) || string.IsNullOrWhiteSpace(txtTenHopDong.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            HopDongDTO hd = new HopDongDTO()
            {
                MaHopDong = txtMaHopDong.Text.Trim(),
                TenHopDong = txtTenHopDong.Text.Trim(),
                LuongCoBan = Convert.ToDecimal(txtLuongCoBan.Text),
                PhuCap = Convert.ToDecimal(txtPhuCap.Text)
            };

            if (hopDongBUS.AddHopDong(hd))
            {
                MessageBox.Show("Thêm hợp đồng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            else
            {
                MessageBox.Show("Thêm hợp đồng thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDataHopDong()
        {
            // Lấy dữ liệu từ BUS (Chức vụ)
            DataTable result = hopDongBUS.GetAllHopDong(); // Giả sử bạn đã cập nhật phương thức này trong BUS

            // Tắt tự động tạo cột
            dgvHD.AutoGenerateColumns = false;

            // Gán dữ liệu vào DataGridView
            dgvHD.DataSource = result;

            // Đảm bảo cột trong DataGridView tương ứng với cột trong cơ sở dữ liệu
            dgvHD.Columns["MaHopDong"].DataPropertyName = "MaHopDong";
            dgvHD.Columns["TenHopDong"].DataPropertyName = "TenHopDong";
            dgvHD.Columns["LuongCoBan"].DataPropertyName = "LuongCoBan";
            dgvHD.Columns["PhuCap"].DataPropertyName = "PhuCap";

            // Đảm bảo rằng các cột đã được thêm vào với đúng tên cột
            if (dgvHD.Columns.Count == 0)
            {
                dgvHD.Columns.Add("MaHopDong", "Mã Hợp Đồng");
                dgvHD.Columns.Add("TenHopDong", "Tên Hợp Đồng");
                dgvHD.Columns.Add("LuongCoBan", "Lương Cơ Bản");
                dgvHD.Columns.Add("PhuCap", "Phụ Cấp");
            }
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
            if (dgvHD.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn hợp đồng cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            HopDongDTO hd = new HopDongDTO()
            {
                MaHopDong = txtMaHopDong.Text.Trim(),
                TenHopDong = txtTenHopDong.Text.Trim(),
                LuongCoBan = Convert.ToDecimal(txtLuongCoBan.Text),
                PhuCap = Convert.ToDecimal(txtPhuCap.Text)
            };

            if (hopDongBUS.UpdateHopDong(hd))
            {
                MessageBox.Show("Cập nhật hợp đồng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
            else
            {
                MessageBox.Show("Cập nhật hợp đồng thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            string keyword = txtTimKiem.Text.Trim();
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
            }
        }


        private void btn_Reset_Click(object sender, EventArgs e)
        {
            // Làm trống các TextBox
            txtMaHopDong.Clear();
            txtTenHopDong.Clear();
            txtLuongCoBan.Clear();
            txtPhuCap.Clear();
        }
    }
}
