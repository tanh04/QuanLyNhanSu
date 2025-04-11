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
            this.ControlBox = false;
            this.BackColor = Color.WhiteSmoke;
            LoadPieChartFromDatabase();
            LoadBarChart_PhongBan();
        }

        private void LoadPieChartFromDatabase()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(@"Data Source=LAPTOP-EI5CLIKE;Initial Catalog=QuanLyNhanSu;Integrated Security=True"))
                {
                    conn.Open();
                    string query = "SELECT CAST(GioiTinh AS NVARCHAR(50)) AS GioiTinh, COUNT(*) AS SoLuong FROM NhanVien GROUP BY GioiTinh";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    pie.Series.Clear();
                    pie.ChartAreas.Clear();
                    pie.Titles.Clear();
                    pie.Legends.Clear();

                    ChartArea chartArea = new ChartArea();
                    chartArea.BackColor = Color.Transparent;
                    pie.ChartAreas.Add(chartArea);

                    Legend legend = new Legend
                    {
                        Docking = Docking.Right,
                        Font = new Font("Segoe UI", 10),
                        ForeColor = Color.Black
                    };
                    pie.Legends.Add(legend);

                    Title title = new Title("Số lượng nhân viên theo giới tính", Docking.Top, new Font("Segoe UI", 14, FontStyle.Bold), Color.Black);
                    pie.Titles.Add(title);

                    Series series = new Series("Giới Tính")
                    {
                        ChartType = SeriesChartType.Pie,
                        Font = new Font("Segoe UI", 10),
                        IsValueShownAsLabel = true,
                        LabelForeColor = Color.White
                    };

                    while (reader.Read())
                    {
                        string gioiTinh = reader["GioiTinh"].ToString().Trim();
                        int soLuong = Convert.ToInt32(reader["SoLuong"]);

                        DataPoint point = new DataPoint();
                        point.SetValueXY(gioiTinh, soLuong);
                        point.Label = $"{gioiTinh}: {soLuong}";

                        if (gioiTinh.Equals("Nam", StringComparison.OrdinalIgnoreCase))
                            point.Color = Color.FromArgb(7, 119, 230);
                        else if (gioiTinh.Equals("Nữ", StringComparison.OrdinalIgnoreCase))
                            point.Color = Color.FromArgb(255, 54, 94);
                        else
                            point.Color = Color.Gray;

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

        private void LoadBarChart_PhongBan()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(@"Data Source=LAPTOP-EI5CLIKE;Initial Catalog=QuanLyNhanSu;Integrated Security=True"))
                {
                    conn.Open();
                    string query = @"
                        SELECT pb.TenPhongBan, COUNT(nv.MaNhanVien) AS SoLuong
                        FROM NhanVien nv
                        JOIN PhongBan pb ON nv.MaPhongBan = pb.MaPhongBan
                        GROUP BY pb.TenPhongBan";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    chartPhongBan.Series.Clear();
                    chartPhongBan.ChartAreas.Clear();
                    chartPhongBan.Titles.Clear();
                    chartPhongBan.Legends.Clear();

                    ChartArea chartArea = new ChartArea("PhongBanArea");
                    chartPhongBan.ChartAreas.Add(chartArea);

                    Series series = new Series("Phòng Ban")
                    {
                        ChartType = SeriesChartType.Column,
                        IsValueShownAsLabel = true,
                        Font = new Font("Segoe UI", 10),
                        Color = Color.MediumSeaGreen
                    };

                    while (reader.Read())
                    {
                        string tenPhongBan = reader["TenPhongBan"].ToString();
                        int soLuong = Convert.ToInt32(reader["SoLuong"]);

                        series.Points.AddXY(tenPhongBan, soLuong);
                    }

                    reader.Close();
                    chartPhongBan.Series.Add(series);

                    Title title = new Title("Số lượng nhân viên theo phòng ban", Docking.Top, new Font("Segoe UI", 12, FontStyle.Bold), Color.Black);
                    chartPhongBan.Titles.Add(title);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải biểu đồ phòng ban: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
