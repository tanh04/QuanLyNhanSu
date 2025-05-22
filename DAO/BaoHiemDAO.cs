using System;
using System.Data.SqlClient;
using System.Data;
using System.Collections.Generic;

namespace QuanLyNhanSu
{
    public class BaoHiemDAO
    {
        private static string connectionString = @"Data Source=LAPTOP-EI5CLIKE;Initial Catalog=QuanLyNhanSu;Integrated Security=True";

        public List<BaoHiemDTO> GetAllBaoHiem()
        {
            List<BaoHiemDTO> result = new List<BaoHiemDTO>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM BaoHiem";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        BaoHiemDTO bh = new BaoHiemDTO()
                        {
                            MaBaoHiem = reader["MaBaoHiem"].ToString(),
                            TenBaoHiem = reader["TenBaoHiem"].ToString(),
                            MucDongBaoHiem = Convert.ToDecimal(reader["MucDongBaoHiem"]),
                            NgayBatDau = Convert.ToDateTime(reader["NgayBatDau"]),
                            NgayKetThuc = Convert.ToDateTime(reader["NgayKetThuc"]),
                            MaNhanVien = reader["MaNhanVien"].ToString(),
                            // Không đọc TrangThai từ DB nữa
                        };
                        result.Add(bh);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching BaoHiem: " + ex.Message);
            }
            return result;
        }

        public bool CheckMaBaoHiemExists(string ma)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM BaoHiem WHERE MaBaoHiem = @ma";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@ma", ma);
                        int count = (int)cmd.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error checking MaBaoHiem: " + ex.Message);
                return false;
            }
        }

        public bool AddBaoHiem(BaoHiemDTO bh)
        {
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    string query = @"INSERT INTO BaoHiem 
                        (MaBaoHiem, TenBaoHiem, MucDongBaoHiem, NgayBatDau, NgayKetThuc, TrangThai, MaNhanVien) 
                        VALUES (@MaBaoHiem, @TenBaoHiem, @MucDongBaoHiem, @NgayBatDau, @NgayKetThuc, @TrangThai, @MaNhanVien)";

                    using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@MaBaoHiem", bh.MaBaoHiem);
                        cmd.Parameters.AddWithValue("@TenBaoHiem", bh.TenBaoHiem);
                        cmd.Parameters.AddWithValue("@MucDongBaoHiem", bh.MucDongBaoHiem);
                        cmd.Parameters.AddWithValue("@NgayBatDau", bh.NgayBatDau);
                        cmd.Parameters.AddWithValue("@NgayKetThuc", bh.NgayKetThuc);
                        cmd.Parameters.AddWithValue("@TrangThai", bh.TrangThai);
                        cmd.Parameters.AddWithValue("@MaNhanVien", bh.MaNhanVien);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error adding BaoHiem: " + ex.Message);
                return false;
            }
        }

        public bool UpdateBaoHiem(BaoHiemDTO bh, string maCu)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"UPDATE BaoHiem SET 
                            MaBaoHiem = @MaMoi,
                            TenBaoHiem = @Ten,
                            MucDongBaoHiem = @Muc,
                            NgayBatDau = @BatDau,
                            NgayKetThuc = @KetThuc,
                            TrangThai = @TrangThai,
                            MaNhanVien = @MaNhanVien
                         WHERE MaBaoHiem = @MaCu";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MaMoi", bh.MaBaoHiem);
                    cmd.Parameters.AddWithValue("@Ten", bh.TenBaoHiem);
                    cmd.Parameters.AddWithValue("@Muc", bh.MucDongBaoHiem);
                    cmd.Parameters.AddWithValue("@BatDau", bh.NgayBatDau);
                    cmd.Parameters.AddWithValue("@KetThuc", bh.NgayKetThuc);
                    cmd.Parameters.AddWithValue("@TrangThai", bh.TrangThai);
                    cmd.Parameters.AddWithValue("@MaNhanVien", bh.MaNhanVien);
                    cmd.Parameters.AddWithValue("@MaCu", maCu);

                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
            }
        }

        public bool DeleteBaoHiem(string MaBaoHiem)
        {
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    string query = @"DELETE FROM BaoHiem WHERE MaBaoHiem = @MaBaoHiem";
                    using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@MaBaoHiem", MaBaoHiem);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deleting BaoHiem: " + ex.Message);
                return false;
            }
        }
       
        public DataTable SearchBaoHiem(string keyword)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT * FROM BaoHiem 
                        WHERE MaBaoHiem LIKE @keyword 
                        OR TenBaoHiem LIKE @keyword";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error searching BaoHiem: " + ex.Message);
            }
            return dt;
        }

        // Tiền đóng bảo hiểm
        public static string LayTenBaoHiem(string maBaoHiem)
        {
            string tenBaoHiem = "";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT TenBaoHiem FROM BaoHiem WHERE MaBaoHiem = @MaBaoHiem";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaBaoHiem", maBaoHiem);
                var result = cmd.ExecuteScalar();
                if (result != null)
                    tenBaoHiem = result.ToString();
            }

            return tenBaoHiem;
        }
        //Tính lương
        public List<BaoHiemDTO> LayDanhSachBaoHiemTheoNhanVien(string maNhanVien)
        {
            var ds = new List<BaoHiemDTO>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM BaoHiem WHERE MaNhanVien = @MaNhanVien";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var bh = new BaoHiemDTO
                            {
                                MaBaoHiem = reader["MaBaoHiem"].ToString(),
                                TenBaoHiem = reader["TenBaoHiem"].ToString(),
                                MucDongBaoHiem = reader["MucDongBaoHiem"] != DBNull.Value ? Convert.ToDecimal(reader["MucDongBaoHiem"]) : 0,
                                NgayBatDau = reader["NgayBatDau"] != DBNull.Value ? Convert.ToDateTime(reader["NgayBatDau"]) : DateTime.MinValue,
                                NgayKetThuc = reader["NgayKetThuc"] != DBNull.Value ? Convert.ToDateTime(reader["NgayKetThuc"]) : DateTime.MinValue,
                                // Không đọc TrangThai từ DB nữa
                                // TrangThai = reader["TrangThai"].ToString()
                                MaNhanVien = reader["MaNhanVien"].ToString(),
                                
                            };
                            ds.Add(bh);
                        }
                    }
                }
            }

            return ds;
        }
        //Tính lương
        public static List<string> LayLoaiBaoHiemTheoNhanVien(string maNhanVien)
        {
            var danhSachLoai = new List<string>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT LoaiBaoHiem FROM BaoHiem WHERE MaNhanVien = @MaNhanVien";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (!reader.IsDBNull(0))
                            {
                                danhSachLoai.Add(reader.GetString(0));
                            }
                        }
                    }
                }
            }
            return danhSachLoai;
        }
        public static string LayMaBaoHiemTheoNhanVien(string maNhanVien)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT TOP 1 MaBaoHiem FROM BaoHiem WHERE MaNhanVien = @MaNhanVien";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                conn.Open();
                var result = cmd.ExecuteScalar();
                return result?.ToString() ?? "";
            }
        }
        public static decimal LayTyLeDongBaoHiemTheoNhanVien(string maNhanVien)
        {
            decimal tongTyLe = 0;

            var danhSachLoai = LayLoaiBaoHiemTheoNhanVien(maNhanVien);

            foreach (var loai in danhSachLoai)
            {
                switch (loai.Trim())
                {
                    case "Bảo hiểm y tế":
                        tongTyLe += 0.05m; // 5%
                        break;
                    case "Bảo hiểm xã hội":
                        tongTyLe += 0.01m;  // 1%
                        break;
                    case "Bảo hiểm tai nạn":
                        tongTyLe += 0.008m; // 0.8%
                        break;
                    default:
                        break;
                }

            }

            return tongTyLe;
        }
        public static decimal TinhTienBaoHiemNhanVien(string maNhanVien)
        {
            decimal tongTien = 0;
            var danhSachBaoHiem = new BaoHiemDAO().LayDanhSachBaoHiemTheoNhanVien(maNhanVien);
            foreach (var bh in danhSachBaoHiem)
            {
                decimal tiLeNhanVienDong = 0;
                string ten = bh.TenBaoHiem?.Trim().ToLowerInvariant() ?? "";

                if (ten.Contains("bảo hiểm y tế"))
                    tiLeNhanVienDong = 0.05m;
                else if (ten.Contains("bảo hiểm xã hội"))
                    tiLeNhanVienDong = 0.01m;
                else if (ten.Contains("bảo hiểm tai nạn"))
                    tiLeNhanVienDong = 0.008m;

                Console.WriteLine($"Loại BH: {ten}, Mức đóng: {bh.MucDongBaoHiem}, Tỷ lệ: {tiLeNhanVienDong}");
                tongTien += bh.MucDongBaoHiem * tiLeNhanVienDong;
            }

            return tongTien;
        }

    }
}
