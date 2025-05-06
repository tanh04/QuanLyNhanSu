using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhanSu
{
    public static class ThuongDAO
    {
        private static string connStr = @"Data Source=DESKTOP-TJAADSE;Initial Catalog=QuanLyNhanSu;Integrated Security=True";

        public static void ThemThuong(ThuongDTO thuong)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"INSERT INTO Thuong (MaThuong, MaNhanVien, LyDo, SoTien, NgayThuong)
                             VALUES (@MaThuong, @MaNhanVien, @LyDo, @SoTien, @NgayThuong)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaThuong", thuong.MaThuong);
                cmd.Parameters.AddWithValue("@MaNhanVien", thuong.MaNhanVien);
                cmd.Parameters.AddWithValue("@LyDo", thuong.LyDo);
                cmd.Parameters.AddWithValue("@SoTien", thuong.SoTien);
                cmd.Parameters.AddWithValue("@NgayThuong", thuong.NgayThuong);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static List<ThuongDTO> LayThuongTheoThangNam(int thang, int nam)
        {
            var ds = new List<ThuongDTO>();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"SELECT * FROM Thuong WHERE MONTH(NgayThuong) = @Thang AND YEAR(NgayThuong) = @Nam";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Thang", thang);
                cmd.Parameters.AddWithValue("@Nam", nam);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ds.Add(new ThuongDTO
                    {
                        MaThuong = reader["MaThuong"].ToString(),
                        MaNhanVien = reader["MaNhanVien"].ToString(),
                        LyDo = reader["LyDo"].ToString(),
                        SoTien = Convert.ToInt32(reader["SoTien"]),
                        NgayThuong = Convert.ToDateTime(reader["NgayThuong"])
                    });
                }
            }

            return ds;
        }

        public static string LayMaThuongMoiNhat()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT TOP 1 MaThuong FROM Thuong ORDER BY MaThuong DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                var result = cmd.ExecuteScalar();
                return result == null ? null : result.ToString();
            }
        }
    }

}
