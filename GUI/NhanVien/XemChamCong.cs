using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QuanLyNhanSu
{
    public partial class XemChamCong : Form
    {
        private string MaNhanVien;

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

                            // Gán dữ liệu lên DataGridView (đã tạo sẵn cột ở Design)
                            //dgvXemChamCong.AutoGenerateColumns = false;

                            // Trước khi gán DataSource, đảm bảo rằng các cột được thêm thủ công nếu cần
                            dgvXemChamCong.Columns.Clear(); // Xóa tất cả các cột hiện tại

                            // Thêm các cột thủ công
                            dgvXemChamCong.Columns.Add(new DataGridViewTextBoxColumn()
                            {
                                Name = "Ngay",
                                HeaderText = "Ngày",
                                DataPropertyName = "Ngay"
                            });

                            dgvXemChamCong.Columns.Add(new DataGridViewTextBoxColumn()
                            {
                                Name = "GioVao",
                                HeaderText = "Giờ Vào",
                                DataPropertyName = "GioVao"
                            });

                            dgvXemChamCong.Columns.Add(new DataGridViewTextBoxColumn()
                            {
                                Name = "GioRa",
                                HeaderText = "Giờ Ra",
                                DataPropertyName = "GioRa"
                            });

                            dgvXemChamCong.Columns.Add(new DataGridViewTextBoxColumn()
                            {
                                Name = "GhiChu",
                                HeaderText = "Ghi Chú",
                                DataPropertyName = "GhiChu"
                            });

                            // Gán lại DataSource
                            dgvXemChamCong.DataSource = dtChamCong;
                            //Chặn sửa  readOnly = true or enable = false
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy thông tin chấm công cho nhân viên này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
    }
}
