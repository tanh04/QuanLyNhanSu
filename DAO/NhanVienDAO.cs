using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;

namespace QuanLyNhanSu
{
    public class NhanVienDAO
    {
        private static string connectionString = @"Data Source=LAPTOP-EI5CLIKE;Initial Catalog=QuanLyNhanSu;Integrated Security=True";

        public List<NhanVienDTO> GetAllNhanVien()
        {
            List<NhanVienDTO> result = new List<NhanVienDTO>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM NhanVien";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    NhanVienDTO nv = new NhanVienDTO()
                    {
                        CCCD = reader["CCCD"].ToString(),
                        HoTen = reader["HoTen"].ToString(),
                        NgayVaoLam = reader["NgayVaoLam"] != DBNull.Value ? Convert.ToDateTime(reader["NgayVaoLam"]) : DateTime.MinValue,
                        MaHopDong = reader["MaHopDong"].ToString(),
                        ConLam = reader["ConLam"] != DBNull.Value ? Convert.ToBoolean(reader["ConLam"]) : false,
                        MaNhanVien = reader["MaNhanVien"].ToString(),
                        NgaySinh = reader["NgaySinh"] != DBNull.Value ? Convert.ToDateTime(reader["NgaySinh"]) : DateTime.MinValue,
                        GioiTinh = reader["GioiTinh"].ToString(),
                        SoDienThoai = reader["SoDienThoai"].ToString(),
                        Email = reader["Email"].ToString(),
                        DiaChi = reader["DiaChi"].ToString(),
                        MaPhongBan = reader["MaPhongBan"].ToString(),
                        MaChucVu = reader["MaChucVu"].ToString(),
                        MaTrinhDo = reader["MaTrinhDo"].ToString(),
                        MaBaoHiem = reader["MaBaoHiem"].ToString()
                    };
                    result.Add(nv);
                }
            }
            return result;
        }

        public bool AddNhanVien(NhanVienDTO nv)
        {
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                try
                {
                    sqlConnection.Open();
                    string query = @"INSERT INTO NhanVien (MaNhanVien, HoTen, CCCD, NgaySinh, SoDienThoai, Email, DiaChi, 
                                                        NgayVaoLam, MaHopDong, MaPhongBan, 
                                                        MaChucVu, MaTrinhDo, MaBaoHiem, GioiTinh) 
                                VALUES (@MaNhanVien, @HoTen, @CCCD, @NgaySinh, @SoDienThoai, @Email, @DiaChi, 
                                        @NgayVaoLam, @MaHopDong, @MaPhongBan, 
                                        @MaChucVu, @MaTrinhDo, @MaBaoHiem, @GioiTinh)";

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
                                   "GioiTinh = @GioiTinh, SoDienThoai = @SoDienThoai, Email = @Email, DiaChi = @DiaChi, " +
                                   "MaPhongBan = @MaPhongBan, MaChucVu = @MaChucVu, MaTrinhDo = @MaTrinhDo, " +
                                   "MaBaoHiem = @MaBaoHiem WHERE MaNhanVien = @MaNhanVien";

                    using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@MaNhanVien", nv.MaNhanVien);
                        cmd.Parameters.AddWithValue("@HoTen", nv.HoTen);
                        cmd.Parameters.AddWithValue("@CCCD", nv.CCCD);
                        cmd.Parameters.AddWithValue("@NgaySinh", nv.NgaySinh);
                        cmd.Parameters.AddWithValue("@GioiTinh", nv.GioiTinh);
                        cmd.Parameters.AddWithValue("@SoDienThoai", nv.SoDienThoai);
                        cmd.Parameters.AddWithValue("@Email", nv.Email);
                        cmd.Parameters.AddWithValue("@DiaChi", nv.DiaChi);
                        cmd.Parameters.AddWithValue("@MaPhongBan", nv.MaPhongBan);
                        cmd.Parameters.AddWithValue("@MaChucVu", nv.MaChucVu);
                        cmd.Parameters.AddWithValue("@MaTrinhDo", nv.MaTrinhDo);
                        cmd.Parameters.AddWithValue("@MaBaoHiem", nv.MaBaoHiem);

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
                    // Ném ngoại lệ ra ngoài để Form xử lý
                    throw new Exception("Lỗi khi tìm kiếm nhân viên: " + ex.Message);
                }
            }

            return dt;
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
            string query = "SELECT MaNhanVien FROM NhanVien";
            return DataProvider.Instance.ExecuteQuery(query);
        }

    }

}
