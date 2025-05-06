using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyNhanSu
{
    public partial class XemChamCong : Form
    {
        private string MaNhanVien;
        private int currentPage = 1;
        private int pageSize = 20;
        private int totalRecords = 0;
        private int totalPages = 0;

        // Constructor
        public XemChamCong(string maNhanVien)
        {
            InitializeComponent();
            this.MaNhanVien = maNhanVien;
            LoadXemChamCong();
        }

        private void LoadXemChamCong()
        {
            string connectionString = @"Data Source=LAPTOP-EI5CLIKE;Initial Catalog=QuanLyNhanSu;Integrated Security=True";
            string query = @"
                SELECT 
                    nv.MaNhanVien, 
                    nv.HoTen, 
                    cc.Ngay, 
                    cc.GioVao, 
                    cc.GioRa,
                    cc.GhiChu
                FROM NhanVien nv
                LEFT JOIN ChamCong cc ON nv.MaNhanVien = cc.MaNhanVien
                WHERE nv.MaNhanVien = @MaNhanVien;";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaNhanVien", MaNhanVien);

                        DataTable dt = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }

                        if (dt.Rows.Count > 0)
                        {
                            // Hiển thị thông tin nhân viên
                            txtMaNhanVien.Text = dt.Rows[0]["MaNhanVien"].ToString();
                            txtTenNhanVien.Text = dt.Rows[0]["HoTen"].ToString();

                            // Tạo bảng chấm công cần hiển thị
                            DataTable dtChamCong = dt.DefaultView.ToTable(false, "Ngay", "GioVao", "GioRa", "GhiChu");

                            totalRecords = dtChamCong.Rows.Count;
                            totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

                            int startRow = (currentPage - 1) * pageSize;
                            DataTable pageData = dtChamCong.Clone();

                            for (int i = startRow; i < startRow + pageSize && i < totalRecords; i++)
                            {
                                pageData.ImportRow(dtChamCong.Rows[i]);
                            }

                            dgvXemChamCong.AutoGenerateColumns = false;
                            dgvXemChamCong.DataSource = pageData;

                            // Gán lại tên các cột nếu chưa có
                            if (dgvXemChamCong.Columns.Count == 0)
                            {
                                dgvXemChamCong.Columns.Add("Ngay", "Ngày");
                                dgvXemChamCong.Columns.Add("GioVao", "Giờ vào");
                                dgvXemChamCong.Columns.Add("GioRa", "Giờ ra");
                                dgvXemChamCong.Columns.Add("GhiChu", "Ghi chú");
                            }

                            // Gán lại property name cho mỗi cột
                            dgvXemChamCong.Columns["Ngay"].DataPropertyName = "Ngay";
                            dgvXemChamCong.Columns["GioVao"].DataPropertyName = "GioVao";
                            dgvXemChamCong.Columns["GioRa"].DataPropertyName = "GioRa";
                            dgvXemChamCong.Columns["GhiChu"].DataPropertyName = "GhiChu";

                            lblTrang.Text = $"Số trang: {currentPage} / {totalPages}";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvXemChamCong_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Nếu cần xử lý click vào cell
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            currentPage = 1;
            LoadXemChamCong();
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                LoadXemChamCong();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                LoadXemChamCong();
            }
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            currentPage = totalPages;
            LoadXemChamCong();
        }
    }
}
