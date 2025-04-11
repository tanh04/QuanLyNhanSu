using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;

namespace QuanLyNhanSu
{
    public class ChucVuDAO
    {
        private static string connectionString = @"Data Source=LAPTOP-EI5CLIKE;Initial Catalog=QuanLyNhanSu;Integrated Security=True";

        public List<ChucVuDTO> GetAllChucVu()
        {
            List<ChucVuDTO> result = new List<ChucVuDTO>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM ChucVu";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        ChucVuDTO cv = new ChucVuDTO()
                        {
                            MaChucVu = reader["MaChucVu"].ToString(),
                            TenChucVu = reader["TenChucVu"].ToString()
                        };
                        result.Add(cv);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching ChucVu: " + ex.Message);
            }
            return result;
        }
        public bool CheckMaChucVuExists(string ma)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM ChucVu WHERE MaChucVu = @ma";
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
                Console.WriteLine("Error checking MaChucVu: " + ex.Message);
                return false;
            }
        }


        public bool AddChucVu(ChucVuDTO cv)
        {
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    string query = @"INSERT INTO ChucVu (MaChucVu, TenChucVu) 
                                VALUES (@MaChucVu, @TenChucVu)";

                    using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@MaChucVu", cv.MaChucVu);
                        cmd.Parameters.AddWithValue("@TenChucVu", cv.TenChucVu);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error adding ChucVu: " + ex.Message);
                return false;
            }
        }

        public bool UpdateChucVu(ChucVuDTO cv, string maCu)
        {
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    string query = @"UPDATE ChucVu  SET 
                                 MaChucVu = @MaMoi,
                                 TenChucVu = @Ten
                                WHERE MaChucVu = @MaCu";
                    using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@MaMoi", cv.MaChucVu);
                        cmd.Parameters.AddWithValue("@Ten", cv.TenChucVu);
                        cmd.Parameters.AddWithValue("@MaCu", maCu);


                        int rows = cmd.ExecuteNonQuery();
                        return rows > 0;

                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi cập nhật chức vụ: " + ex.Message);
                return false;
            }

        }
        public bool DeleteChucVu(string MaChucVu)
        {
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    string query = @"DELETE FROM ChucVu WHERE MaChucVu = @MaChucVu";
                    using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@MaChucVu", MaChucVu);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi xóa chức vụ: " + ex.Message);
                return false;
            }
        }

        public DataTable SearchChucVu(string keyword)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                SELECT * FROM ChucVu 
                WHERE MaChucVu LIKE @keyword 
                OR TenChucVu LIKE @keyword";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Thêm tham số vào câu lệnh SQL, tìm kiếm cả mã và tên chức vụ
                        cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error searching ChucVu: " + ex.Message);
            }
            return dt;
        }

    }
}
