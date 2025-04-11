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
                            TrangThai = reader["TrangThai"].ToString(),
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
                //if (CheckMaBaoHiemExists(bh.MaBaoHiem))
                //{
                //    Console.WriteLine("Mã bảo hiểm đã tồn tại.");
                //    return false; // Không thêm nếu mã trùng
                //}

                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    string query = @"INSERT INTO BaoHiem (MaBaoHiem, TenBaoHiem, MucDongBaoHiem, NgayBatDau, NgayKetThuc, TrangThai) 
                            VALUES (@MaBaoHiem, @TenBaoHiem, @MucDongBaoHiem, @NgayBatDau, @NgayKetThuc, @TrangThai)";

                    using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@MaBaoHiem", bh.MaBaoHiem);
                        cmd.Parameters.AddWithValue("@TenBaoHiem", bh.TenBaoHiem);
                        cmd.Parameters.AddWithValue("@MucDongBaoHiem", bh.MucDongBaoHiem);
                        cmd.Parameters.AddWithValue("@NgayBatDau", bh.NgayBatDau);
                        cmd.Parameters.AddWithValue("@NgayKetThuc", bh.NgayKetThuc);
                        cmd.Parameters.AddWithValue("@TrangThai", bh.TrangThai);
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
                            TrangThai = @TrangThai
                         WHERE MaBaoHiem = @MaCu";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@MaMoi", bh.MaBaoHiem);
                    cmd.Parameters.AddWithValue("@Ten", bh.TenBaoHiem);
                    cmd.Parameters.AddWithValue("@Muc", bh.MucDongBaoHiem);
                    cmd.Parameters.AddWithValue("@BatDau", bh.NgayBatDau);
                    cmd.Parameters.AddWithValue("@KetThuc", bh.NgayKetThuc);
                    cmd.Parameters.AddWithValue("@TrangThai", bh.TrangThai);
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
    }
}
