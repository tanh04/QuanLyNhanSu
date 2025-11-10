using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;

namespace QuanLyNhanSu
{
    public class NhanVienDAO
    {
        private static string connectionString = Connection.ConnectionString;
        public DataTable GetAllNhanVien()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
               SELECT
                NhanVien.MaNhanVien AS 'MaNhanVien',
                NhanVien.HoTen AS 'HoTen',
                NhanVien.CCCD AS 'CCCD',
                NhanVien.NgayVaoLam AS 'NgayVaoLam',
                HopDong.TenHopDong AS 'TenHopDong',
                NhanVien.AnhNhanVien AS 'AnhNhanVien',
                NhanVien.NgaySinh AS 'NgaySinh',
                NhanVien.GioiTinh AS 'GioiTinh',
                NhanVien.SoDienThoai AS 'SoDienThoai',
                NhanVien.Email AS 'Email',
                NhanVien.DiaChi AS 'DiaChi',
                PhongBan.TenPhongBan AS 'TenPhongBan',
                ChucVu.TenChucVu AS 'TenChucVu',
                TrinhDo.TenTrinhDo AS 'TenTrinhDo',
                BaoHiem.TenBaoHiem AS 'TenBaoHiem',
                NhanVien.MaTaiKhoan AS 'MaTaiKhoan'
            FROM
                NhanVien
            LEFT JOIN PhongBan ON NhanVien.MaPhongBan = PhongBan.MaPhongBan
            LEFT JOIN ChucVu ON NhanVien.MaChucVu = ChucVu.MaChucVu
            LEFT JOIN TaiKhoan ON NhanVien.MaTaiKhoan = TaiKhoan.MaTaiKhoan
            LEFT JOIN TrinhDo ON NhanVien.MaTrinhDo = TrinhDo.MaTrinhDo
            LEFT JOIN HopDong ON NhanVien.MaHopDong = HopDong.MaHopDong
            LEFT JOIN BaoHiem ON NhanVien.MaBaoHiem = BaoHiem.MaBaoHiem

        ";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.Fill(dt);
            }

            return dt;
        }

        public bool AddNhanVien(NhanVienDTO nv)
        {
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                try
                {
                    sqlConnection.Open();
                    string query = @"INSERT INTO NhanVien (
                        MaNhanVien, HoTen, CCCD, NgaySinh, SoDienThoai, Email, DiaChi,
                        NgayVaoLam, MaHopDong, MaPhongBan,
                        MaChucVu, MaTrinhDo, MaBaoHiem, GioiTinh, MaTaiKhoan, AnhNhanVien
                    ) VALUES (
                        @MaNhanVien, @HoTen, @CCCD, @NgaySinh, @SoDienThoai, @Email, @DiaChi,
                        @NgayVaoLam, @MaHopDong, @MaPhongBan,
                        @MaChucVu, @MaTrinhDo, @MaBaoHiem, @GioiTinh, @MaTaiKhoan, @AnhNhanVien
                    )
                    ";

                    using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@MaNhanVien", nv.MaNhanVien);
                        cmd.Parameters.AddWithValue("@HoTen", nv.HoTen);
                        cmd.Parameters.AddWithValue("@CCCD", nv.CCCD);
                        cmd.Parameters.AddWithValue("@NgaySinh", nv.NgaySinh);
                        cmd.Parameters.AddWithValue("@SoDienThoai", nv.SoDienThoai);
                        cmd.Parameters.AddWithValue("@Email", nv.Email);
                        cmd.Parameters.AddWithValue("@DiaChi", nv.DiaChi);
                        cmd.Parameters.AddWithValue("@NgayVaoLam", nv.NgayVaoLam);
                        cmd.Parameters.AddWithValue("@MaHopDong", nv.MaHopDong);
                        cmd.Parameters.AddWithValue("@MaPhongBan", nv.MaPhongBan);
                        cmd.Parameters.AddWithValue("@MaChucVu", nv.MaChucVu);
                        cmd.Parameters.AddWithValue("@MaTrinhDo", nv.MaTrinhDo);
                        cmd.Parameters.AddWithValue("@MaBaoHiem", nv.MaBaoHiem);
                        cmd.Parameters.AddWithValue("@GioiTinh", nv.GioiTinh);
                        cmd.Parameters.AddWithValue("@MaTaiKhoan", nv.MaTaiKhoan ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@AnhNhanVien", nv.AnhNhanVien ?? (object)DBNull.Value);


                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error while adding employee: " + ex.Message);
                    return false;
                }
            }
        }
        public bool UpdateNhanVien(NhanVienDTO nv)
        {
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                try
                {
                    sqlConnection.Open();
                    string query = "UPDATE NhanVien SET HoTen = @HoTen, CCCD = @CCCD, NgaySinh = @NgaySinh, " +
                                   "GioiTinh = @GioiTinh, SoDienThoai = @SoDienThoai, Email = @Email, DiaChi = @DiaChi, AnhNhanVien = @AnhNhanVien, " +
                                   "MaPhongBan = @MaPhongBan, MaChucVu = @MaChucVu, MaTrinhDo = @MaTrinhDo, MaBaoHiem = @MaBaoHiem, " +
                                   "MaTaiKhoan = @MaTaiKhoan " + // Giữ 1 dòng duy nhất
                                   "WHERE MaNhanVien = @MaNhanVien";

                    using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@MaNhanVien", nv.MaNhanVien);
                        cmd.Parameters.AddWithValue("@HoTen", nv.HoTen);
                        cmd.Parameters.AddWithValue("@CCCD", nv.CCCD);
                        cmd.Parameters.AddWithValue("@NgaySinh", nv.NgaySinh);
                        cmd.Parameters.AddWithValue("@GioiTinh", nv.GioiTinh);
                        cmd.Parameters.AddWithValue("@AnhNhanVien", nv.AnhNhanVien ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@SoDienThoai", nv.SoDienThoai);
                        cmd.Parameters.AddWithValue("@Email", nv.Email);
                        cmd.Parameters.AddWithValue("@DiaChi", nv.DiaChi);
                        cmd.Parameters.AddWithValue("@MaPhongBan", nv.MaPhongBan);
                        cmd.Parameters.AddWithValue("@MaChucVu", nv.MaChucVu);
                        cmd.Parameters.AddWithValue("@MaTrinhDo", nv.MaTrinhDo);
                        cmd.Parameters.AddWithValue("@MaBaoHiem", nv.MaBaoHiem);
                        cmd.Parameters.AddWithValue("@MaTaiKhoan", nv.MaTaiKhoan);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Lỗi khi cập nhật nhân viên: " + ex.Message);
                    return false;
                }
            }
        }

        public bool DeleteNhanVien(string MaNhanVien)
        {
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                try
                {
                    sqlConnection.Open();
                    string query = "DELETE FROM NhanVien WHERE MaNhanVien = @MaNhanVien";


                    using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@MaNhanVien", MaNhanVien);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error while deleting employee: " + ex.Message);
                    return false;
                }
            }
        }

        public DataTable TimKiemNhanVien(string keyword)
        {
            DataTable dt = new DataTable();

            // Câu lệnh SQL sử dụng collation phân biệt chữ hoa và chữ thường
            string sql = "SELECT * FROM NhanVien WHERE MaNhanVien COLLATE Latin1_General_BIN LIKE @keyword OR HoTen COLLATE Latin1_General_BIN LIKE @keyword";

            // Tạo kết nối đến cơ sở dữ liệu
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    // Tạo câu lệnh SQL
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        // Thêm tham số cho câu lệnh SQL
                        command.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                        // Mở kết nối
                        connection.Open();

                        // Tạo bộ chuyển đổi dữ liệu và điền dữ liệu vào DataTable
                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dt); // Lấy dữ liệu vào DataTable
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error while adding employee: " + ex.Message);
                    dt.Columns.Add("Success");
                    DataRow row = dt.NewRow();
                    row["Success"] = false;
                    dt.Rows.Add(row);
                }
            }

            return dt;
        }
        public bool IsMaNhanVienExists(string maNV)
        {
            string query = "SELECT COUNT(*) FROM NhanVien WHERE MaNhanVien = @maNV";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@maNV", maNV);

                connection.Open();
                int count = (int)command.ExecuteScalar();
                return count > 0;
            }
        }
        public DataTable GetDanhSachTrinhDo()
        {
            string query = "SELECT MaTrinhDo, TenTrinhDo FROM TrinhDo";
            return DataProvider.Instance.ExecuteQuery(query);
        }
        public DataTable GetDanhSachPhongBan()
        {
            string query = "SELECT MaPhongBan, TenPhongBan FROM PhongBan";
            return DataProvider.Instance.ExecuteQuery(query);
        }
        public DataTable GetDanhSachChucVu()
        {
            string query = "SELECT MaChucVu, TenChucVu FROM ChucVu";
            return DataProvider.Instance.ExecuteQuery(query);
        }
        public DataTable GetDanhSachHopDong()
        {
            string query = "SELECT MaHopDong, TenHopDong FROM HopDong";
            return DataProvider.Instance.ExecuteQuery(query);
        }
        public DataTable GetDanhSachBaoHiem()
        {
            string query = "SELECT MaBaoHiem, TenBaoHiem FROM BaoHiem";
            return DataProvider.Instance.ExecuteQuery(query);
        }

        ///KẾ TOÁN
        public static DataTable LayTatCaNhanVien()
        {
            string query = "SELECT MaNhanVien, HoTen FROM NhanVien";
            return DataProvider.Instance.ExecuteQuery(query);
        }
        public static string LayChucVuTheoMaNhanVien(string maNhanVien)
        {
            string maChucVu = null;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT MaChucVu FROM NhanVien WHERE MaNhanVien = @MaNV";  // Query lấy chức vụ theo mã nhân viên
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNV", maNhanVien);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    maChucVu = reader["MaChucVu"].ToString();  // Lấy mã chức vụ
                }
            }
            return maChucVu;
        }
        public static List<NhanVienDTO> LayTatCa()
        {
            var list = new List<NhanVienDTO>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(@"
                SELECT nv.MaNhanVien, nv.MaChucVu, cv.TenChucVu
                FROM NhanVien nv
                JOIN ChucVu cv ON nv.MaChucVu = cv.MaChucVu", conn);

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    list.Add(new NhanVienDTO
                    {
                        MaNhanVien = reader["MaNhanVien"].ToString(),
                        MaChucVu = reader["MaChucVu"].ToString(),
                        TenChucVu = reader["TenChucVu"].ToString()
                    });
                }
            }
            return list;
        }

        public static NhanVienDTO LayTheoMa(string maNV)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
            SELECT nv.MaNhanVien, nv.MaChucVu, cv.TenChucVu
            FROM NhanVien nv
            INNER JOIN ChucVu cv ON nv.MaChucVu = cv.MaChucVu
            WHERE nv.MaNhanVien = @maNV";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@maNV", maNV);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new NhanVienDTO
                        {
                            MaNhanVien = reader["MaNhanVien"].ToString(),
                            MaChucVu = reader["MaChucVu"].ToString(),
                            TenChucVu = reader["TenChucVu"].ToString()
                        };
                    }
                }
            }
            return null;
        }

        public static bool KiemTraTonTaiMaNhanVien(string maNV)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM NhanVien WHERE MaNhanVien = @MaNV";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNV", maNV);

                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
    }

}
