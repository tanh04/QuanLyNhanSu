using System;
using System.Windows.Forms;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;
using MaterialSkin.Controls;

namespace QuanLyNhanSu
{
    public partial class FormTrinhDo : Form
    {
        private int currentPage = 1;
        private int pageSize = 20;
        private int totalRecords = 0;
        private int totalPages = 0;

        private TrinhDoBus trinhDoBUS = new TrinhDoBus();

        public FormTrinhDo()
        {
            InitializeComponent();
            this.btn_Them.Click += new System.EventHandler(this.btn_Them_Click);
            this.btn_Sua.Click += new EventHandler(this.btn_Sua_Click);
            this.btn_Xoa.Click += new EventHandler(this.btn_Xoa_Click);
            this.btn_TimKiem.Click += new EventHandler(this.btn_TimKiem_Click);
            this.btn_Reset.Click += new EventHandler(this.btn_Reset_Click);
            this.dgvTD.CellClick += new DataGridViewCellEventHandler(this.dgvTD_CellContentClick);
            LoadData();
        }

        private void LoadDataTrinhDo()
        {
            DataTable allData = trinhDoBUS.GetAllTrinhDo();
            totalRecords = allData.Rows.Count;
            totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            int startRow = (currentPage - 1) * pageSize;
            DataTable pageData = allData.Clone();

            for (int i = startRow; i < startRow + pageSize && i < totalRecords; i++)
            {
                pageData.ImportRow(allData.Rows[i]);
            }

            dgvTD.AutoGenerateColumns = false;
            dgvTD.DataSource = pageData;

            // Đảm bảo rằng các cột đã được thêm vào với đúng tên cột
            if (dgvTD.Columns.Count == 0)
            {
                dgvTD.Columns.Add("MaTrinhDo", "Mã Trình Độ");
                dgvTD.Columns.Add("TenTrinhDo", "Tên Trình Đô");
            }

            // Đảm bảo cột trong DataGridView tương ứng với cột trong cơ sở dữ liệu
            dgvTD.Columns["MaTrinhDo"].DataPropertyName = "MaTrinhDo";
            dgvTD.Columns["TenTrinhDo"].DataPropertyName = "TenTrinhDo";

        }

        private void LoadData()
        {
            LoadDataTrinhDo();
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out string error, true))
            {
                MessageBox.Show("Dữ liệu không hợp lệ:\n" + error, "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // Kiểm tra mã bảo hiểm đã tồn tại trước khi thêm
            if (trinhDoBUS.IsMaTrinhDoExists(txtMaTrinhDo.Text.Trim()))
            {
                MessageBox.Show("Mã trình độ đã tồn tại!");
                return;
            }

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
            if (string.IsNullOrEmpty(txtMaTrinhDo.Text))
            {
                MessageBox.Show("Vui lòng chọn trình độ cần cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInput(out string error, false))
            {
                MessageBox.Show("Dữ liệu không hợp lệ:\n" + error, "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy mã gốc từ dòng đang chọn
            string maCu = dgvTD.SelectedRows[0].Cells["MaTrinhDo"].Value.ToString();
            string maMoi = txtMaTrinhDo.Text.Trim();

            // Nếu người dùng đổi mã, kiểm tra xem mã mới có bị trùng không
            if (maCu != maMoi && trinhDoBUS.IsMaTrinhDoExists(maMoi))
            {
                MessageBox.Show("Mã trình độ mới đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            TrinhDoDTO td = new TrinhDoDTO()
            {
                MaTrinhDo = txtMaTrinhDo.Text,
                TenTrinhDo = txtTenTrinhDo.Text,
            };

            bool success = trinhDoBUS.UpdateTrinhDo(td, maCu); // Truyền cả mã cũ để cập nhật

            if (success)
            {
                MessageBox.Show("Cập nhật trình độ thành công.");
                LoadData();
            }
            else
            {
                MessageBox.Show("Cập nhật trình độ thất bại.");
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
            string keyword = materialTimKiem.Text.Trim();
            dgvTD.DataSource = trinhDoBUS.SearchTrinhDo(keyword);
        }

        private bool ValidateInput(out string errorMessage, bool isAddMode = true)
        {
            errorMessage = "";

            string patternMa = @"^[\p{L}0-9\s]{1,50}$";
            if (!Regex.IsMatch(txtMaTrinhDo.Text.Trim(), patternMa))
                errorMessage += "- Mã trình độ không hợp lệ (không quá 50 ký tự, không chứa ký tự đặc biệt).\n";

            string input = txtTenTrinhDo.Text.Trim();
            Regex regex = new Regex(@"^[\p{L}\s]{1,50}$");
            if (string.IsNullOrEmpty(input) || !regex.IsMatch(input))
                errorMessage += "- Tên trình độ không hợp lệ (chỉ chứa chữ cái, tối đa 50 ký tự).\n";
            return string.IsNullOrEmpty(errorMessage);

        }
        private void btnFirst_Click(object sender, EventArgs e)
        {
            currentPage = 1;
            LoadDataTrinhDo();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                LoadDataTrinhDo();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                LoadDataTrinhDo();
            }
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            currentPage = totalPages;
            LoadDataTrinhDo();
        }

    }
}
