using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace QuanLyNhanSu
{
    public static class PhatDAO
    {
        private static string connectionString = Connection.connectionString;
        public static string TaoMaPhatMoi()
        {
            string maPhat = "MP001";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT TOP 1 MaPhat FROM Phat ORDER BY MaPhat DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                var result = cmd.ExecuteScalar();

                if (result != null)
                {
                    string maCu = result.ToString(); // VD: MP009
                    int so = int.Parse(maCu.Substring(2));
                    maPhat = "MP" + (so + 1).ToString("D3");
                }
            }

            return maPhat;
        }

        public static bool ThemPhat(string maNhanVien, string ghiChu, decimal soTienPhat, DateTime ngayPhat)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string checkQuery = @"SELECT COUNT(*) FROM Phat WHERE MaNhanVien = @MaNhanVien AND LyDoPhat = @LyDoPhat AND NgayPhat = @NgayPhat";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                checkCmd.Parameters.AddWithValue("@LyDoPhat", ghiChu);
                checkCmd.Parameters.AddWithValue("@NgayPhat", ngayPhat);

                int count = (int)checkCmd.ExecuteScalar();
                if (count > 0)
                    return false;

                string maPhat = TaoMaPhatMoi();

                string insertQuery = @"INSERT INTO Phat (MaPhat, MaNhanVien, LyDoPhat, SoTienPhat, NgayPhat)
                                       VALUES (@MaPhat, @MaNhanVien, @LyDoPhat, @SoTienPhat, @NgayPhat)";
                SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                insertCmd.Parameters.AddWithValue("@MaPhat", maPhat);
                insertCmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                insertCmd.Parameters.AddWithValue("@LyDoPhat", ghiChu);
                insertCmd.Parameters.AddWithValue("@SoTienPhat", soTienPhat);
                insertCmd.Parameters.AddWithValue("@NgayPhat", ngayPhat);

                insertCmd.ExecuteNonQuery();
                return true;
            }
        }

        public static List<PhatDTO> LayPhatTheoThangNam(int thang, int nam)
        {
            var ds = new List<PhatDTO>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT * FROM Phat 
            WHERE MONTH(NgayPhat) = @Thang AND YEAR(NgayPhat) = @Nam";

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
                        LyDoPhat = reader["LyDoPhat"].ToString(),
                        SoTienPhat = Convert.ToDecimal(reader["SoTienPhat"]),
                        NgayPhat = Convert.ToDateTime(reader["NgayPhat"])
                    });
                }
            }

            return ds;
        }


        public static string LayMaPhatMoiNhat()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT TOP 1 MaPhat FROM Phat ORDER BY MaPhat DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                var result = cmd.ExecuteScalar();
                return result == null ? null : result.ToString();
            }
        }

        public static void ThemPhatTuChamCong()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
                    SELECT MaNhanVien, GhiChu, Ngay,
                           CASE 
                               WHEN GhiChu = N'Nghỉ' THEN 300000
                               WHEN GhiChu = N'Trễ' THEN 100000
                               ELSE 0
                           END AS SoTienPhat
                    FROM ChamCong
                    WHERE GhiChu = N'Nghỉ' OR GhiChu = N'Trễ'
                    ORDER BY Ngay ASC";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                var danhSachPhat = new List<(string maNV, string lyDo, decimal soTien, DateTime ngay)>();
                while (reader.Read())
                {
                    string maNV = reader["MaNhanVien"].ToString();
                    string lyDo = reader["GhiChu"].ToString();
                    decimal soTien = Convert.ToDecimal(reader["SoTienPhat"]);
                    DateTime ngay = Convert.ToDateTime(reader["Ngay"]);

                    danhSachPhat.Add((maNV, lyDo, soTien, ngay));
                }
                reader.Close();

                // Gọi lại để thêm từng bản ghi
                foreach (var item in danhSachPhat)
                {
                    ThemPhat(item.maNV, item.lyDo, item.soTien, item.ngay);
                }
            }
        }

        public static decimal LayTienPhatTheoMa(string maPhat)
        {
            if (string.IsNullOrEmpty(maPhat))
                return 0; // Không có mã phạt thì mặc định không bị phạt

            decimal tienPhat = 0;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT SoTienPhat FROM Phat WHERE MaPhat = @MaPhat";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaPhat", maPhat);
                conn.Open();

                var result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    tienPhat = Convert.ToDecimal(result);
                }
            }
            return tienPhat;
        }


        public static string LayMaPhatTheoNhanVien(string maNhanVien, int thang, int nam)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT TOP 1 MaPhat FROM Phat
                         WHERE MaNhanVien = @MaNhanVien AND
                               MONTH(NgayPhat) = @Thang AND
                               YEAR(NgayPhat) = @Nam";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                cmd.Parameters.AddWithValue("@Thang", thang);
                cmd.Parameters.AddWithValue("@Nam", nam);
                conn.Open();

                var result = cmd.ExecuteScalar();
                return result?.ToString(); // trả về null nếu không có
            }
        }

        // ✅ Lấy tổng tiền phạt trong tháng cho một nhân viên
        public static decimal LayTongTienPhatTheoNhanVien(string maNhanVien, int thang, int nam)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
        SELECT SUM(SoTienPhat) FROM Phat
        WHERE MaNhanVien = @MaNhanVien
          AND MONTH(NgayPhat) = @Thang
          AND YEAR(NgayPhat) = @Nam";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                cmd.Parameters.AddWithValue("@Thang", thang);
                cmd.Parameters.AddWithValue("@Nam", nam);

                conn.Open();
                object result = cmd.ExecuteScalar();
                return result != DBNull.Value ? Convert.ToDecimal(result) : 0;
            }
        }

    }
}
