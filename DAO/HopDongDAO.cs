using System;
using System.Data.SqlClient;
using System.Data;
using System.Collections.Generic;

namespace QuanLyNhanSu
{
    public class HopDongDAO
    {
        private static string connectionString = Connection.ConnectionString;
        public List<HopDongDTO> GetAllHopDong()
        {
            List<HopDongDTO> result = new List<HopDongDTO>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM HopDong";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        HopDongDTO hd = new HopDongDTO()
                        {
                            MaHopDong = reader["MaHopDong"].ToString(),
                            TenHopDong = reader["TenHopDong"].ToString(),
                            LuongCoBan = Convert.ToDecimal(reader["LuongCoBan"]),
                            PhuCap = Convert.ToDecimal(reader["PhuCap"]),
                            MaNhanVien = reader["MaNhanVien"].ToString()
                        };
                        result.Add(hd);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching HopDong: " + ex.Message);
            }
            return result;
        }

        public bool CheckMaHopDongExists(string ma)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM HopDong WHERE MaHopDong = @ma";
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
                Console.WriteLine("Error checking MaHopDong: " + ex.Message);
                return false;
            }
        }

        public bool AddHopDong(HopDongDTO hd)
        {
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    string query = @"INSERT INTO HopDong (MaHopDong, TenHopDong, LuongCoBan, PhuCap, MaNhanVien) 
                                     VALUES (@MaHopDong, @TenHopDong, @LuongCoBan, @PhuCap, @MaNhanVien)";

                    using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@MaHopDong", hd.MaHopDong);
                        cmd.Parameters.AddWithValue("@TenHopDong", hd.TenHopDong);
                        cmd.Parameters.AddWithValue("@LuongCoBan", hd.LuongCoBan);
                        cmd.Parameters.AddWithValue("@PhuCap", hd.PhuCap);
                        cmd.Parameters.AddWithValue("@MaNhanVien", hd.MaNhanVien);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error adding HopDong: " + ex.Message);
                return false;
            }
        }
        public bool IsNhanVienDaCoHopDong(string maNhanVien)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM HopDong WHERE MaNhanVien = @MaNhanVien";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);
                        int count = (int)cmd.ExecuteScalar();
                        return count > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error checking MaNhanVien in HopDong: " + ex.Message);
                return false;
            }
        }

        public bool UpdateHopDong(HopDongDTO hd, string maCu)
        {
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    string query = @"UPDATE HopDong  
                                     SET MaHopDong = @MaMoi,
                                         TenHopDong = @TenHopDong, 
                                         LuongCoBan = @LuongCoBan, 
                                         PhuCap = @PhuCap,
                                        MaNhanVien = @MaNhanVien
                                     WHERE MaHopDong = @MaCu";

                    using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@MaMoi", hd.MaHopDong);
                        cmd.Parameters.AddWithValue("@TenHopDong", hd.TenHopDong);
                        cmd.Parameters.AddWithValue("@LuongCoBan", hd.LuongCoBan);
                        cmd.Parameters.AddWithValue("@PhuCap", hd.PhuCap);
                        cmd.Parameters.AddWithValue("@MaNhanVien", hd.MaNhanVien);
                        cmd.Parameters.AddWithValue("@MaCu", maCu);

                        int rows = cmd.ExecuteNonQuery();
                        return rows > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating HopDong: " + ex.Message);
                return false;
            }
        }

        public bool DeleteHopDong(string MaHopDong)
        {
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    string query = @"DELETE FROM HopDong WHERE MaHopDong = @MaHopDong";
                    using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@MaHopDong", MaHopDong);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deleting HopDong: " + ex.Message);
                return false;
            }
        }

        public DataTable SearchHopDong(string keyword)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT * FROM HopDong 
                        WHERE MaHopDong LIKE @keyword 
                        OR TenHopDong LIKE @keyword";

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
                Console.WriteLine("Error searching HopDong: " + ex.Message);
            }
            return dt;
        }

        // Tính lương: lấy hợp đồng mới nhất theo nhân viên
        public static HopDongDTO LayHopDongTheoNhanVien(string maNhanVien)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"
        SELECT TOP 1 * FROM HopDong
        WHERE MaNhanVien = @MaNhanVien
        ORDER BY NgayBatDau DESC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaNhanVien", maNhanVien);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new HopDongDTO
                    {
                        MaHopDong = reader["MaHopDong"].ToString(),
                        MaNhanVien = reader["MaNhanVien"].ToString(),
                        LuongCoBan = Convert.ToDecimal(reader["LuongCoBan"]),
                        PhuCap = reader["PhuCap"] != DBNull.Value ? Convert.ToDecimal(reader["PhuCap"]) : 0,
                        NgayBatDau = Convert.ToDateTime(reader["NgayBatDau"]),
                        NgayKetThuc = Convert.ToDateTime(reader["NgayKetThuc"])
                    };
                }
            }

            return null;
        }

    }
}
