using System;
using System.Data.SqlClient;
using System.Data;
using System.Collections.Generic;

namespace QuanLyNhanSu
{
    public class TrinhDoDAO
    {
        private static string connectionString = @"Data Source=LAPTOP-EI5CLIKE;Initial Catalog=QuanLyNhanSu;Integrated Security=True";

        public List<TrinhDoDTO> GetAllTrinhDo()
        {
            List<TrinhDoDTO> result = new List<TrinhDoDTO>();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM TrinhDo";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        TrinhDoDTO td = new TrinhDoDTO()
                        {
                            MaTrinhDo = reader["MaTrinhDo"].ToString(),
                            TenTrinhDo = reader["TenTrinhDo"].ToString()
                        };
                        result.Add(td);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error fetching TrinhDo: " + ex.Message);
            }
            return result;
        }
        public bool CheckMaTrinhDoExists(string ma)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM TrinhDo WHERE MaTrinhDo = @ma";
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
                Console.WriteLine("Error checking MaTrinhDo: " + ex.Message);
                return false;
            }
        }

        public bool AddTrinhDo(TrinhDoDTO td)
        {
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    string query = @"INSERT INTO TrinhDo (MaTrinhDo, TenTrinhDo) 
                                VALUES (@MaTrinhDo, @TenTrinhDo)";

                    using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@MaTrinhDo", td.MaTrinhDo);
                        cmd.Parameters.AddWithValue("@TenTrinhDo", td.TenTrinhDo);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error adding TrinhDo: " + ex.Message);
                return false;
            }
        }

        public bool UpdateTrinhDo(TrinhDoDTO td, string maCu)
        {
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    string query = @"UPDATE TrinhDo  SET 
                                 MaTrinhDo = @MaMoi,
                                 TenTrinhDo = @TenTrinhDo
                                WHERE MaTrinhDo= @MaCu";
                    using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@MaTrinhDo", td.MaTrinhDo);
                        cmd.Parameters.AddWithValue("@TenTrinhDo", td.TenTrinhDo);
                        cmd.Parameters.AddWithValue("@MaCu", maCu);


                        int rows = cmd.ExecuteNonQuery();
                        return rows > 0;


                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi cập nhật trình độ: " + ex.Message);
                return false;
            }
        }

        public bool DeleteTrinhDo(string MaTrinhDo)
        {
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    string query = @"DELETE FROM TrinhDo WHERE MaTrinhDo = @MaTrinhDo";
                    using (SqlCommand cmd = new SqlCommand(query, sqlConnection))
                    {
                        cmd.Parameters.AddWithValue("@MaTrinhDo", MaTrinhDo);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi khi xóa trình độ: " + ex.Message);
                return false;
            }
        }

        public DataTable SearchTrinhDo(string keyword)
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                SELECT * FROM TrinhDo 
                WHERE MaTrinhDo LIKE @keyword 
                OR TenTrinhDo LIKE @keyword";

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
                Console.WriteLine("Error searching TrinhDo: " + ex.Message);
            }
            return dt;
        }
    }
}
