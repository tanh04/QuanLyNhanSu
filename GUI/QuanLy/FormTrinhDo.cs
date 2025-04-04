using System;
using System.Windows.Forms;
using System.Data;

namespace QuanLyNhanSu
{
    public partial class FormTrinhDo : Form
    {
        private TrinhDoBus trinhDoBUS = new TrinhDoBus();

        public FormTrinhDo()
        {
            InitializeComponent();
            this.btn_Sua.Click += new EventHandler(this.btn_Sua_Click);
            this.btn_Xoa.Click += new EventHandler(this.btn_Xoa_Click);
            this.btn_TimKiem.Click += new EventHandler(this.btn_TimKiem_Click);
            this.btn_Reset.Click += new EventHandler(this.btn_Reset_Click);
            this.dgvTD.CellClick += new DataGridViewCellEventHandler(this.dgvTD_CellContentClick);
            LoadData();
        }

        private void LoadDataTrinhDo()
        {
            // Lấy dữ liệu từ BUS (Chức vụ)
            DataTable result = trinhDoBUS.GetAllTrinhDo(); // Giả sử bạn đã cập nhật phương thức này trong BUS

            // Tắt tự động tạo cột
            dgvTD.AutoGenerateColumns = false;

            // Gán dữ liệu vào DataGridView
            dgvTD.DataSource = result;

            // Đảm bảo cột trong DataGridView tương ứng với cột trong cơ sở dữ liệu
            dgvTD.Columns["MaTrinhDo"].DataPropertyName = "MaTrinhDo";
            dgvTD.Columns["TenTrinhDo"].DataPropertyName = "TenTrinhDo";

            // Đảm bảo rằng các cột đã được thêm vào với đúng tên cột
            if (dgvTD.Columns.Count == 0)
            {
                dgvTD.Columns.Add("MaTrinhDo", "Mã Trình Độ");
                dgvTD.Columns.Add("TenTrinhDo", "Tên Trình Đô");
            }

        }

        private void LoadData()
        {
            LoadDataTrinhDo();
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            TrinhDoDTO newTrinhDo = new TrinhDoDTO
            {
                MaTrinhDo = txtMaTrinhDo.Text,
                TenTrinhDo = txtTenTrinhDo.Text
            };

            bool isAdded = trinhDoBUS.AddTrinhDo(newTrinhDo);

            if (isAdded)
            {
                MessageBox.Show("Thêm trình độ thành công.");
                LoadData();
            }
            else
            {
                MessageBox.Show("Thêm trình độ thất bại.");
            }
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtMaTrinhDo.Text))
                {
                    MessageBox.Show("Vui lòng chọn trình độ cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                TrinhDoDTO td = new TrinhDoDTO()
                {
                    MaTrinhDo = txtMaTrinhDo.Text,
                    TenTrinhDo = txtTenTrinhDo.Text,
                };

                bool success = trinhDoBUS.UpdateTrinhDo(td);

                if (success)
                {
                    MessageBox.Show("Cập nhật trình độ thành công!");
                    LoadData();
                }
                else
                {
                    MessageBox.Show("Không thể cập nhật trình độ. Kiểm tra lại dữ liệu.");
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
                if (dgvTD.SelectedRows.Count > 0)
                {
                    string MaTrinhDo = dgvTD.SelectedRows[0].Cells["MaTrinhDo"].Value.ToString();

                    bool isDeleted = trinhDoBUS.DeleteTrinhDo(MaTrinhDo);

                    if (isDeleted)
                    {
                        MessageBox.Show("Xóa trình độ thành công.");
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("Xóa trình độ thất bại.");
                    }
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn trình độ cần xóa.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void dgvTD_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMaTrinhDo.Text = dgvTD.Rows[e.RowIndex].Cells["MaTrinhDo"].Value.ToString();
                txtTenTrinhDo.Text = dgvTD.Rows[e.RowIndex].Cells["TenTrinhDo"].Value.ToString();
            }
        }

        private void btn_Reset_Click(object sender, EventArgs e)
        {
            txtMaTrinhDo.Clear();
            txtTenTrinhDo.Clear();
        }

        private void btn_TimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            dgvTD.DataSource = trinhDoBUS.SearchTrinhDo(keyword);
        }
    }
}
