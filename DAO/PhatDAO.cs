using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace QuanLyNhanSu
{
    public static class PhatDAO
    {
        private static string connStr = @"Data Source=DESKTOP-TJAADSE;Initial Catalog=QuanLyNhanSu;Integrated Security=True";

        public static void ThemPhat(PhatDTO phat)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"INSERT INTO Phat (MaPhat, MaNhanVien, LyDo, SoTien, NgayPhat)
                                 VALUES (@MaPhat, @MaNhanVien, @LyDo, @SoTien, @NgayPhat)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaPhat", phat.MaPhat);
                cmd.Parameters.AddWithValue("@MaNhanVien", phat.MaNhanVien);
                cmd.Parameters.AddWithValue("@LyDo", phat.LyDo);
                cmd.Parameters.AddWithValue("@SoTien", phat.SoTien);
                cmd.Parameters.AddWithValue("@NgayPhat", phat.NgayPhat);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public static List<PhatDTO> LayPhatTheoThangNam(int thang, int nam)
        {
            var ds = new List<PhatDTO>();

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"SELECT * FROM Phat WHERE MONTH(NgayPhat) = @Thang AND YEAR(NgayPhat) = @Nam";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Thang", thang);
                cmd.Parameters.AddWithValue("@Nam", nam);
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ds.Add(new PhatDTO
                    {
                        MaPhat = reader["MaPhat"].ToString(),
                        MaNhanVien = reader["MaNhanVien"].ToString(),
                        LyDo = reader["LyDo"].ToString(),
                        SoTien = Convert.ToInt32(reader["SoTien"]),
                        NgayPhat = Convert.ToDateTime(reader["NgayPhat"])
                    });
                }
            }

            return ds;
        }
        public static string LayMaPhatMoiNhat()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT TOP 1 MaPhat FROM Phat ORDER BY MaPhat DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                var result = cmd.ExecuteScalar();
                return result == null ? null : result.ToString();
            }
        }

    }
}
