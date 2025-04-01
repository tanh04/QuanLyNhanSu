using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace QuanLyNhanSu
{
    public partial class FormDashboard : Form
    {
        public FormDashboard()
        {
            InitializeComponent();
        }

        private void FormDashboard_Load(object sender, EventArgs e)
        {
            this.ControlBox = false; // Ẩn nút X, -, 🗖
            LoadPieChartFromDatabase();
        }

        private void LoadPieChartFromDatabase()
        {
            
            try
            {
                using (SqlConnection conn = new SqlConnection("Server=.;Database=QuanLyNhanSu;Trusted_Connection=True;TrustServerCertificate=True;"))
                {
                    conn.Open();
                    string query = "SELECT CAST(GioiTinh AS NVARCHAR(50)) AS GioiTinh, COUNT(*) AS SoLuong FROM NhanVien GROUP BY GioiTinh";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    pie.Series.Clear();
                    Series series = new Series("Giới Tính")
                    {
                        ChartType = SeriesChartType.Pie
                    };

                    // Xóa tiêu đề cũ
                    pie.Titles.Clear();
                    pie.Titles.Add("Số lượng nhân viên theo giới tính").Font = new Font("Arial", 14, FontStyle.Bold);

                    while (reader.Read())
                    {
                        string gioiTinh = reader["GioiTinh"].ToString().Trim();
                        int soLuong = Convert.ToInt32(reader["SoLuong"]);

                        DataPoint point = new DataPoint();
                        point.SetValueXY(gioiTinh, soLuong);
                        point.Label = $"{gioiTinh}: {soLuong}";

                        // Đặt màu sắc cho từng giới tính
                        if (gioiTinh.Equals("Nam", StringComparison.OrdinalIgnoreCase))
                            point.Color = Color.FromArgb(7, 119, 230);
                        else if (gioiTinh.Equals("Nữ", StringComparison.OrdinalIgnoreCase))
                            point.Color = Color.FromArgb(255, 54, 94);
                        else
                            point.Color = Color.Gray; // Trường hợp khác

                        series.Points.Add(point);
                    }

                    reader.Close();
                    pie.Series.Add(series);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải biểu đồ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
