using System;
using System.Windows.Forms;
using System.Data;

namespace QuanLyNhanSu
{
    public partial class FormBaoHiem : Form
    {
        BaoHiemBus baoHiemBUS = new BaoHiemBus();

        public FormBaoHiem()
        {
            InitializeComponent();
            this.btn_Them.Click += new System.EventHandler(this.btn_Them_Click);
            this.btn_Sua.Click += new System.EventHandler(this.btn_Sua_Click);
            this.btn_Xoa.Click += new System.EventHandler(this.btn_Xoa_Click);
            this.btn_TimKiem.Click += new System.EventHandler(this.btn_TimKiem_Click);
            this.btn_Reset.Click += new System.EventHandler(this.btn_Reset_Click);
            this.dgvBH.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBH_CellContentClick);

            // Tải dữ liệu cho ComboBox và DataGridView khi người dùng nhấn nút Load
            LoadData(); // Tải danh sách nhân viên vào DataGridView

        }
        private void LoadDataBaoHiem()
        {
            // Lấy dữ liệu từ BUS (Bảo hiểm)
            DataTable result = baoHiemBUS.GetAllBaoHiem(); // Giả sử bạn đã cập nhật phương thức này trong BUS để lấy tất cả các trường

            // Tắt tự động tạo cột
            dgvBH.AutoGenerateColumns = false;

            // Gán dữ liệu vào DataGridView
            dgvBH.DataSource = result;

            // Đảm bảo cột trong DataGridView tương ứng với cột trong cơ sở dữ liệu
            dgvBH.Columns["MaBaoHiem"].DataPropertyName = "MaBaoHiem";
            dgvBH.Columns["TenBaoHiem"].DataPropertyName = "TenBaoHiem";
            dgvBH.Columns["MucDongBaoHiem"].DataPropertyName = "MucDongBaoHiem";
            dgvBH.Columns["NgayBatDau"].DataPropertyName = "NgayBatDau";
            dgvBH.Columns["NgayKetThuc"].DataPropertyName = "NgayKetThuc";
            dgvBH.Columns["TrangThai"].DataPropertyName = "TrangThai";

            // Đảm bảo rằng các cột đã được thêm vào với đúng tên cột nếu chưa có
            if (dgvBH.Columns.Count == 0)
            {
                dgvBH.Columns.Add("MaBaoHiem", "Mã Bảo Hiểm");
                dgvBH.Columns.Add("TenBaoHiem", "Tên Bảo Hiểm");
                dgvBH.Columns.Add("MucDongBaoHiem", "Mức Đóng Bảo Hiểm");
                dgvBH.Columns.Add("NgayBatDau", "Ngày Bắt Đầu");
                dgvBH.Columns.Add("NgayKetThuc", "Ngày Kết Thúc");
                dgvBH.Columns.Add("TrangThai", "Trạng Thái");
            }
        }
        public void LoadData()
        {
            // Tải dữ liệu cho ComboBox và DataGridView
            LoadDataBaoHiem(); // Tải danh sách chức vụ vào DataGridView
        }
        private void FormChucVu_Load(object sender, EventArgs e)
        {
            //LoadData();
        }
        private void btn_Sua_Click(object sender, EventArgs e)
        {
            // Kiểm tra nếu mã nhân viên trống
            if (string.IsNullOrEmpty(txtMaBaoHiem.Text))
            {
                MessageBox.Show("Vui lòng chọn bảo hiểm cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            BaoHiemDTO bh = new BaoHiemDTO()
            {
                MaBaoHiem = txtMaBaoHiem.Text.Trim(),
                TenBaoHiem = txtTenBaoHiem.Text.Trim(),
                MucDongBaoHiem = Convert.ToDecimal(txtMucDongBaoHiem.Text),
                NgayBatDau = dtNgayBatDau.Value,
                NgayKetThuc = dtNgayKetThuc.Value,
                TrangThai = radioConHan.Checked ? "ConHan" : "HetHan",
            };

            bool success = baoHiemBUS.UpdateBaoHiem(bh);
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
            BaoHiemDTO bh = new BaoHiemDTO()
            {
                MaBaoHiem = txtMaBaoHiem.Text.Trim(),
                TenBaoHiem = txtTenBaoHiem.Text.Trim(),
                MucDongBaoHiem = Convert.ToDecimal(txtMucDongBaoHiem.Text),
                NgayBatDau = dtNgayBatDau.Value,
                NgayKetThuc = dtNgayKetThuc.Value,
                TrangThai = radioConHan.Checked ? "ConHan" : "HetHan",
            };

            bool isAdded = baoHiemBUS.AddBaoHiem(bh);
            if (isAdded)
            {
                MessageBox.Show("Thêm bảo hiểm thành công.");
                LoadData();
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
                radioConHan.Checked = trangThai == "ConHan";
                radioHetHan.Checked = trangThai == "HetHan";

            }
        }

        private void btn_Reset_Click(object sender, EventArgs e)
        {
            txtMaBaoHiem.Clear();
            txtTenBaoHiem.Clear();
            txtMucDongBaoHiem.Clear();
            radioConHan.Checked = true;
            dtNgayBatDau.Value = DateTime.Now;
            dtNgayKetThuc.Value = DateTime.Now;
        }

        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            dgvBH.DataSource = baoHiemBUS.SearchBaoHiem(keyword);


        }
    }
}
