using QuanLyNhanSu;
using System.Collections.Generic;
using System.Data;
using System;
using System.Data.SqlClient;

namespace QuanLyNhanSu
{
    public static class TinhLuongDAO
    {
        private static string connectionString = Connection.ConnectionString;
        public static decimal LayPhuCapTuHopDong(string maHopDong)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT PhuCap FROM HopDong WHERE MaHopDong = @MaHopDong";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaHopDong", maHopDong);
                conn.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                    return Convert.ToDecimal(result);
                else
                    return 0;
            }
        }

        public static List<TinhLuongDTO> LayTatCaTinhLuong()
        {
            var ds = new List<TinhLuongDTO>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                SELECT TLC.MaTinhLuong, TLC.MaNhanVien, NV.HoTen AS TenNhanVien,
                       TLC.MaChucVu, TLC.TenChucVu,
                       TLC.LuongCoBan
                FROM TinhLuong TLC
                LEFT JOIN NhanVien NV ON TLC.MaNhanVien = NV.MaNhanVien
            ";

                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    ds.Add(new TinhLuongDTO
                    {
                        MaTinhLuong = reader["MaTinhLuong"].ToString(),
                        MaNhanVien = reader["MaNhanVien"].ToString(),
                        TenNhanVien = reader["TenNhanVien"].ToString(),
                        MaChucVu = reader["MaChucVu"].ToString(),
                        TenChucVu = reader["TenChucVu"].ToString(),
                        LuongCoBan = reader["LuongCoBan"] != DBNull.Value ? Convert.ToDecimal(reader["LuongCoBan"]) : 0,
                        PhuCap = 0, // Default value since column doesn't exist
                        TongLuong = 0, // Default value since column doesn't exist
                        Thang = 0, // Default value since column doesn't exist
                        Nam = 0, // Default value since column doesn't exist
                        MaHopDong = "", // Default value since column doesn't exist
                        NgayTinhLuong = DateTime.Now, // Default value since column doesn't exist
                        MaThuong = "", // Default value since column doesn't exist
                        MaPhat = "", // Default value since column doesn't exist
                        MaBaoHiem = "" // Default value since column doesn't exist
                    });
                }
            }
            return ds;
        }
        public static bool KiemTraDaTinhLuong(string maNhanVien, int thang, int nam)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // Since Thang and Nam columns don't exist, we'll just check if the employee has any salary record
                string query = "SELECT COUNT(*) FROM TinhLuong WHERE MaNhanVien = @MaNhanVien";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);

                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        public static bool ThemTinhLuong(TinhLuongDTO tl)
        {
            //if (tl.NgayTinhLuong.Day != DateTime.DaysInMonth(tl.NgayTinhLuong.Year, tl.NgayTinhLuong.Month))
            //{
            //    return false;
            //}

            // Lấy phụ cấp từ bảng HopDong nếu chưa có hoặc bằng 0
            if (tl.PhuCap == 0 && !string.IsNullOrEmpty(tl.MaHopDong))
            {
                tl.PhuCap = LayPhuCapTuHopDong(tl.MaHopDong);
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
        INSERT INTO TinhLuong
        (MaNhanVien, MaChucVu, LuongCoBan, TenChucVu)
        VALUES
        (@MaNhanVien, @MaChucVu, @LuongCoBan, @TenChucVu)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNhanVien", tl.MaNhanVien);
                cmd.Parameters.AddWithValue("@MaChucVu", tl.MaChucVu);
                cmd.Parameters.AddWithValue("@LuongCoBan", tl.LuongCoBan);
                cmd.Parameters.AddWithValue("@TenChucVu", tl.TenChucVu ?? "");
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public static bool XoaTinhLuong(string maTinhLuong)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM TinhLuong WHERE MaTinhLuong = @MaTinhLuong";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaTinhLuong", maTinhLuong);

                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
