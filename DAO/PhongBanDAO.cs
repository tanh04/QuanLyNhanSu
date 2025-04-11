using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;

namespace QuanLyNhanSu
{
    public class PhongBanDAO
    {
        private static string connectionString = @"Data Source=LAPTOP-EI5CLIKE;Initial Catalog=QuanLyNhanSu;Integrated Security=True";

        public List<PhongBanDTO> GetAllPhongBan()
        {
            List<PhongBanDTO> result = new List<PhongBanDTO>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM PhongBan";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        PhongBanDTO pb = new PhongBanDTO()
                        {
                            MaPhongBan = reader["MaPhongBan"].ToString(),
                            TenPhongBan = reader["TenPhongBan"].ToString()
                        };
                        result.Add(pb);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching PhongBan: " + ex.Message);
            }
            return result;
        }
        public bool CheckPhongBanExists(string ma)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM PhongBan WHERE MaPhongBan = @ma";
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
                Console.WriteLine("Error checking MaPhongban: " + ex.Message);
                return false;
            }
        }


        public bool AddPhongBan(PhongBanDTO pb)
        {
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    string query = @"INSERT INTO PhongBan (MaPhongBan, TenPhongBan) 
                                VALUES (@MaPhongBan, @TenPhongBan)";

                    using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@MaPhongBan", pb.MaPhongBan);
                        cmd.Parameters.AddWithValue("@TenPhongBan", pb.TenPhongBan);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error adding PhongBan: " + ex.Message);
                return false;
            }
        }

        public bool UpdatePhongBan(PhongBanDTO pb, string maCu)
        {
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    string query = @"UPDATE Phongban  SET 
                                 MaPhongBan = @MaMoi,
                                 TenPhongBan = @TenPhongBan
                                WHERE MaPhongBan = @MaCu";
                    using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@MaPhongBan", pb.MaPhongBan);
                        cmd.Parameters.AddWithValue("@TenPhongBan", pb.TenPhongBan);
                        cmd.Parameters.AddWithValue("@MaCu", maCu);


                        int rows = cmd.ExecuteNonQuery();
                        return rows > 0;


                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi cập nhật Phòng ban: " + ex.Message);
                return false;
            }
        }

        public bool DeletePhongBan(string MaPhongBan)
        {
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    string query = @"DELETE FROM PhongBan WHERE MaPhongBan = @MaPhongBan";
                    using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@MaPhongBan", MaPhongBan);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deleting PhongBan: " + ex.Message);
                return false;
            }
        }

        public DataTable SearchPhongBan(string keyword)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                SELECT * FROM PhongBan 
                WHERE MaPhongBan LIKE @keyword 
                OR TenPhongBan LIKE @keyword";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        // Add parameter for search keyword, searching both code and name
                        cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error searching PhongBan: " + ex.Message);
            }
            return dt;
        }
    }
}
