using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

namespace QuanLyNhanSu
{
    public static class ThuongDAO
    {
        private static string connectionString = Connection.connectionString;
        // Lấy mã thưởng mới nhất trong DB (theo thứ tự giảm dần)
        public static string LayMaThuongMoiNhat()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT TOP 1 MaThuong FROM Thuong ORDER BY MaThuong DESC";
                SqlCommand cmd = new SqlCommand(query, conn);
                conn.Open();
                var result = cmd.ExecuteScalar();
                return result == null ? null : result.ToString();
            }
        }

        // Sinh mã thưởng tiếp theo dựa trên mã mới nhất
        public static string SinhMaThuongTiepTheo()
        {
            int so = 1;
            string maThuong;
            do
            {
                maThuong = $"THUONG{so:0000}";
                so++;
            }
            while (MaThuongDaTonTai(maThuong)); // kiểm tra mã đã tồn tại chưa
            return maThuong;
        }

        // Kiểm tra thưởng đã tồn tại (theo MaNhanVien, LyDo, Thang, Nam)
        public static bool ThuongDaTonTai(string maNV, string lyDo, DateTime ngayThuong)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT COUNT(*) FROM Thuong
                    WHERE MaNhanVien = @MaNhanVien AND LyDo = @LyDo AND
                          MONTH(NgayThuong) = @Thang AND YEAR(NgayThuong) = @Nam";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNhanVien", maNV);
                cmd.Parameters.AddWithValue("@LyDo", lyDo);
                cmd.Parameters.AddWithValue("@Thang", ngayThuong.Month);
                cmd.Parameters.AddWithValue("@Nam", ngayThuong.Year);

                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
        //Tính thưởng truy xuất từ bảng chấm công
        public static string LayMaChamCong(string maNhanVien, DateTime ngay)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT TOP 1 MaChamCong FROM ChamCong WHERE MaNhanVien = @maNV AND Ngay = @ngay";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@maNV", maNhanVien);
                cmd.Parameters.AddWithValue("@ngay", ngay);
                conn.Open();

                object result = cmd.ExecuteScalar();
                return result != null ? result.ToString() : null;
            }
        }

        public static List<ThuongDTO> TinhDanhSachThuong(int thang, int nam)
        {
            var danhSach = new List<ThuongDTO>();
            var tangCaTheoNgay = LayTangCaTheoThangNam(thang, nam);

            string maCuoi = LayMaThuongMoiNhat();
            int maTangDan = 1;
            if (!string.IsNullOrEmpty(maCuoi) && maCuoi.StartsWith("THUONG"))
            {
                int so = int.Parse(maCuoi.Substring(6));
                maTangDan = so + 1;
            }

            foreach (var cc in tangCaTheoNgay)
            {
                string maNV = cc.MaNhanVien;
                float gioTangCa = cc.GioTangCa;
                DateTime ngay = cc.Ngay;

                decimal soTienThuong = 0;
                if (gioTangCa == 1)
                    soTienThuong = 100_000m;
                else if (gioTangCa == 2)
                    soTienThuong = 250_000m;
                else if (gioTangCa == 4)
                    soTienThuong = 500_000m;
                else
                    continue; // Không thưởng các mức khác

                string lyDo = $"Tăng ca {gioTangCa} giờ";

                if (ThuongDaTonTai(maNV, lyDo, ngay))
                    continue;

                // ✅ Lấy MaChamCong tương ứng
                string maChamCong = LayMaChamCong(maNV, ngay);
                if (string.IsNullOrEmpty(maChamCong))
                    continue; // Không có chấm công → không tạo thưởng

                string maThuong;
                do
                {
                    maThuong = $"THUONG{maTangDan++:0000}";
                }
                while (MaThuongDaTonTai(maThuong));

                var thuong = new ThuongDTO
                {
                    MaThuong = maThuong,
                    MaNhanVien = maNV,
                    LyDo = lyDo,
                    SoTien = soTienThuong,
                    NgayThuong = ngay,
                    MaChamCong = maChamCong // ✅ Gán MaChamCong
                };

                danhSach.Add(thuong);
            }

            return danhSach;
        }

        public static bool MaThuongDaTonTai(string maThuong)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM Thuong WHERE MaThuong = @maThuong";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@maThuong", maThuong);
                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        // Thêm thưởng mới
        public static bool ThemThuong(ThuongDTO thuong)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Thuong (MaThuong, MaNhanVien, LyDo, SoTien, NgayThuong, MaChamCong)
                 VALUES (@MaThuong, @MaNhanVien, @LyDo, @SoTien, @NgayThuong, @MaChamCong)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaThuong", thuong.MaThuong);
                cmd.Parameters.AddWithValue("@MaNhanVien", thuong.MaNhanVien);
                cmd.Parameters.AddWithValue("@LyDo", thuong.LyDo);
                cmd.Parameters.AddWithValue("@SoTien", thuong.SoTien);
                cmd.Parameters.AddWithValue("@NgayThuong", thuong.NgayThuong);
                // 👇 Cho phép null nếu thêm tay
                cmd.Parameters.AddWithValue("@MaChamCong", string.IsNullOrEmpty(thuong.MaChamCong)
                    ? (object)DBNull.Value
                    : thuong.MaChamCong);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
        public static int ChuyenTangCaSangThuong(int thang, int nam)
        {
            var danhSach = TinhDanhSachThuong(thang, nam);
            int count = 0;
            foreach (var thuong in danhSach)
            {
                if (ThemThuong(thuong))
                    count++;
            }
            return count;
        }

        // Lấy danh sách thưởng theo tháng, năm
        public static List<ThuongDTO> LayThuongTheoThangNam(int thang, int nam)
        {
            var danhSach = new List<ThuongDTO>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
            SELECT MaThuong, MaNhanVien, LyDo, SoTien, NgayThuong
            FROM Thuong
            WHERE MONTH(NgayThuong) = @Thang AND YEAR(NgayThuong) = @Nam";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Thang", thang);
                cmd.Parameters.AddWithValue("@Nam", nam);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    danhSach.Add(new ThuongDTO
                    {
                        MaThuong = reader["MaThuong"].ToString(),
                        MaNhanVien = reader["MaNhanVien"].ToString(),
                        LyDo = reader["LyDo"].ToString(),
                        SoTien = Convert.ToDecimal(reader["SoTien"]),
                        NgayThuong = Convert.ToDateTime(reader["NgayThuong"])
                    });
                }
            }

            return danhSach;
        }
        public static bool XoaThuong(string maThuong)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    // Xóa dữ liệu liên quan trong bảng TinhLuong trước
                    string queryDeleteTinhLuong = "DELETE FROM TinhLuong WHERE MaThuong = @MaThuong";
                    SqlCommand cmdTinhLuong = new SqlCommand(queryDeleteTinhLuong, conn, transaction);
                    cmdTinhLuong.Parameters.AddWithValue("@MaThuong", maThuong);
                    cmdTinhLuong.ExecuteNonQuery();

                    // Xóa dữ liệu liên quan trong bảng ChamCong (nếu có liên quan)
                    string queryDeleteChamCong = "DELETE FROM ChamCong WHERE MaChamCong = @MaThuong";
                    SqlCommand cmdChamCong = new SqlCommand(queryDeleteChamCong, conn, transaction);
                    cmdChamCong.Parameters.AddWithValue("@MaThuong", maThuong);
                    cmdChamCong.ExecuteNonQuery();

                    // Xóa bản ghi trong bảng Thuong
                    string queryDeleteThuong = "DELETE FROM Thuong WHERE MaThuong = @MaThuong";
                    SqlCommand cmdThuong = new SqlCommand(queryDeleteThuong, conn, transaction);
                    cmdThuong.Parameters.AddWithValue("@MaThuong", maThuong);
                    int rowsAffected = cmdThuong.ExecuteNonQuery();

                    transaction.Commit();
                    return rowsAffected > 0;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        // Cập nhật thưởng
        public static bool CapNhatThuong(ThuongDTO thuong)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Thuong
                                 SET MaNhanVien = @MaNhanVien,
                                     LyDo = @LyDo,
                                     SoTien = @SoTien,
                                     NgayThuong = @NgayThuong
                                 WHERE MaThuong = @MaThuong";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaThuong", thuong.MaThuong);
                cmd.Parameters.AddWithValue("@MaNhanVien", thuong.MaNhanVien);
                cmd.Parameters.AddWithValue("@LyDo", thuong.LyDo);
                cmd.Parameters.AddWithValue("@SoTien", thuong.SoTien);
                cmd.Parameters.AddWithValue("@NgayThuong", thuong.NgayThuong);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // Lấy tiền thưởng theo mã
        public static decimal LayTienThuongTheoMa(string maThuong)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT SoTien FROM Thuong WHERE MaThuong = @MaThuong";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaThuong", maThuong);
                conn.Open();
                var result = cmd.ExecuteScalar();
                return result == null ? 0 : Convert.ToDecimal(result);
            }
        }

        // Lấy danh sách tăng ca theo tháng năm để tính thưởng tự động
        public static List<ChamCongDTO> LayTangCaTheoThangNam(int thang, int nam)
        {
            var ds = new List<ChamCongDTO>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT MaNhanVien, Ngay, GhiChu, GioTangCa
                    FROM ChamCong
                    WHERE MONTH(Ngay) = @Thang AND YEAR(Ngay) = @Nam
                      AND GhiChu LIKE N'Tăng ca%'";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Thang", thang);
                cmd.Parameters.AddWithValue("@Nam", nam);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    ds.Add(new ChamCongDTO
                    {
                        MaNhanVien = reader["MaNhanVien"].ToString(),
                        Ngay = Convert.ToDateTime(reader["Ngay"]),
                        GhiChu = reader["GhiChu"].ToString(),
                        GioTangCa = float.Parse(reader["GioTangCa"].ToString())
                    });
                }
            }

            return ds;
        }

        // Lấy mã thưởng theo nhân viên và tháng năm
        public static string LayMaThuongTheoNhanVien(string maNhanVien, int thang, int nam)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT TOP 1 MaThuong FROM Thuong
                                 WHERE MaNhanVien = @MaNhanVien AND
                                       MONTH(NgayThuong) = @Thang AND
                                       YEAR(NgayThuong) = @Nam";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                cmd.Parameters.AddWithValue("@Thang", thang);
                cmd.Parameters.AddWithValue("@Nam", nam);

                conn.Open();
                var result = cmd.ExecuteScalar();
                return result == null ? "" : result.ToString();
            }
        }
        // Lấy tổng tiền thưởng trong tháng cho một nhân viên
        public static decimal LayTongTienThuongTheoNhanVien(string maNhanVien, int thang, int nam)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
        SELECT SUM(SoTien) FROM Thuong
        WHERE MaNhanVien = @MaNhanVien
          AND MONTH(NgayThuong) = @Thang
          AND YEAR(NgayThuong) = @Nam";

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
