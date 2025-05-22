using QuanLyNhanSu;
using System.Collections.Generic;
using System.Data;
using System;
using System.Data.SqlClient;

namespace QuanLyNhanSu
{
    public static class TinhLuongDAO
    {
        private static string connectionString = @"Data Source=LAPTOP-EI5CLIKE;Initial Catalog=QuanLyNhanSu;Integrated Security=True";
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
                SELECT TL.MaTinhLuong, TL.MaNhanVien, NV.HoTen AS TenNhanVien,
                       TL.MaChucVu, CV.TenChucVu,
                       TL.LuongCoBan, TL.PhuCap, TL.TongLuong,
                       TL.Thang, TL.Nam,
                       TL.MaHopDong, TL.NgayTinhLuong,
                       TL.MaThuong, TL.MaPhat, TL.MaBaoHiem
                FROM TinhLuong TL
                LEFT JOIN NhanVien NV ON TL.MaNhanVien = NV.MaNhanVien
                LEFT JOIN ChucVu CV ON TL.MaChucVu = CV.MaChucVu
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
                        PhuCap = reader["PhuCap"] != DBNull.Value ? Convert.ToDecimal(reader["PhuCap"]) : 0,
                        TongLuong = reader["TongLuong"] != DBNull.Value ? Convert.ToDecimal(reader["TongLuong"]) : 0,
                        Thang = Convert.ToInt32(reader["Thang"]),
                        Nam = Convert.ToInt32(reader["Nam"]),
                        MaHopDong = reader["MaHopDong"].ToString(),
                        NgayTinhLuong = Convert.ToDateTime(reader["NgayTinhLuong"]),
                        MaThuong = reader["MaThuong"].ToString(),
                        MaPhat = reader["MaPhat"].ToString(),
                        MaBaoHiem = reader["MaBaoHiem"].ToString()
                    });
                }
            }
            return ds;
        }
        public static bool KiemTraDaTinhLuong(string maNhanVien, int thang, int nam)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM TinhLuong WHERE MaNhanVien = @MaNhanVien AND Thang = @Thang AND Nam = @Nam";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                cmd.Parameters.AddWithValue("@Thang", thang);
                cmd.Parameters.AddWithValue("@Nam", nam);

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
        (MaNhanVien, MaChucVu, LuongCoBan, TongLuong,
         Thang, Nam, MaHopDong, NgayTinhLuong,
         MaThuong, MaPhat, MaBaoHiem, PhuCap)
        VALUES
        (@MaNhanVien, @MaChucVu, @LuongCoBan, @TongLuong,
         @Thang, @Nam, @MaHopDong, @NgayTinhLuong,
         @MaThuong, @MaPhat, @MaBaoHiem, @PhuCap)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNhanVien", tl.MaNhanVien);
                cmd.Parameters.AddWithValue("@MaChucVu", tl.MaChucVu);
                cmd.Parameters.AddWithValue("@LuongCoBan", tl.LuongCoBan);
                cmd.Parameters.AddWithValue("@TongLuong", tl.TongLuong);
                cmd.Parameters.AddWithValue("@Thang", tl.Thang);
                cmd.Parameters.AddWithValue("@Nam", tl.Nam);
                cmd.Parameters.AddWithValue("@MaHopDong", tl.MaHopDong);
                cmd.Parameters.AddWithValue("@NgayTinhLuong", tl.NgayTinhLuong);
                cmd.Parameters.AddWithValue("@MaThuong", string.IsNullOrEmpty(tl.MaThuong) ? (object)DBNull.Value : tl.MaThuong);
                cmd.Parameters.AddWithValue("@MaPhat", string.IsNullOrEmpty(tl.MaPhat) ? (object)DBNull.Value : tl.MaPhat);
                cmd.Parameters.AddWithValue("@MaBaoHiem", string.IsNullOrEmpty(tl.MaBaoHiem) ? (object)DBNull.Value : tl.MaBaoHiem);
                cmd.Parameters.AddWithValue("@PhuCap", tl.PhuCap);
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
