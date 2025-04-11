using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyNhanSu
{
    public partial class FormPhanQuyen : Form
    {
        private string connectionString = "Data Source=LAPTOP-EI5CLIKE;Initial Catalog=QuanLyNhanSu;Integrated Security=True";

        public FormPhanQuyen()
        {
            InitializeComponent();

            // Gán sự kiện
            dgvTK.CellClick += new DataGridViewCellEventHandler(dgvTK_CellClick);
            this.Load += new EventHandler(FormPhanQuyen_Load);
        }

        // Load form
        private void FormPhanQuyen_Load(object sender, EventArgs e)
        {
            LoadTaiKhoan();
            LoadComboBoxData();
        }

        // Load tài khoản vào DataGridView
        private void LoadTaiKhoan()
        {
            string query = "SELECT TenTaiKhoan, MaNhanVien, MaVaiTro FROM TaiKhoan";
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    adapter.Fill(dt);
                }

                // Tắt tự động tạo cột
                dgvTK.AutoGenerateColumns = false;

                // Gán đúng cột đã tạo trong Designer
                dgvTK.Columns["TenTaiKhoan"].DataPropertyName = "TenTaiKhoan";
                dgvTK.Columns["MaNhanVien"].DataPropertyName = "MaNhanVien";
                dgvTK.Columns["MaVaiTro"].DataPropertyName = "MaVaiTro";

                // Gán dữ liệu
                dgvTK.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải tài khoản: " + ex.Message);
            }
        }

        // Load vai trò vào ComboBox
        private void LoadComboBoxData()
        {
            string query = "SELECT MaVaiTro, TenVaiTro FROM VaiTro";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    cbVaiTro.DataSource = dt;
                    cbVaiTro.DisplayMember = "TenVaiTro";
                    cbVaiTro.ValueMember = "MaVaiTro";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải vai trò: " + ex.Message);
            }
        }

        // Khi người dùng click vào 1 dòng trong DataGridView
        private void dgvTK_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvTK.Rows.Count)
            {
                DataGridViewRow row = dgvTK.Rows[e.RowIndex];

                if (row.Cells["TenTaiKhoan"].Value != null)
                    materialTenTaiKhoan.Text = row.Cells["TenTaiKhoan"].Value.ToString();

                if (row.Cells["MaVaiTro"].Value != null)
                    cbVaiTro.SelectedValue = row.Cells["MaVaiTro"].Value.ToString();
            }
        }

        // Cập nhật vai trò tài khoản
        private void materialbtn_CapNhat_Click(object sender, EventArgs e)
        {
            string tenTaiKhoan = materialTenTaiKhoan.Text.Trim();

            if (string.IsNullOrEmpty(tenTaiKhoan))
            {
                MessageBox.Show("Vui lòng nhập tên tài khoản!");
                return;
            }

            if (cbVaiTro.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn vai trò!");
                return;
            }

            string vaiTro = cbVaiTro.SelectedValue.ToString();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "UPDATE TaiKhoan SET MaVaiTro = @MaVaiTro WHERE TenTaiKhoan = @TenTaiKhoan";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaVaiTro", vaiTro);
                    cmd.Parameters.AddWithValue("@TenTaiKhoan", tenTaiKhoan);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Cập nhật vai trò thành công!");
                        LoadTaiKhoan();
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy tài khoản!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi cập nhật vai trò: " + ex.Message);
                }
            }
        }
    }
}
