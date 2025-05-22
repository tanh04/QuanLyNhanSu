using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace QuanLyNhanSu
{
    public class ChucNangDAO
    {
        private string connectionString = @"Data Source=localhost;Initial Catalog=QuanLyNhanSu;Integrated Security=True";

        public List<ChucNangDTO> LayDanhSachChucNang()
        {
            List<ChucNangDTO> danhSachChucNang = new List<ChucNangDTO>();

            string query = "SELECT MaChucNang, TenChucNang FROM ChucNang";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    ChucNangDTO chucNang = new ChucNangDTO
                    {
                        MaChucNang = reader.GetString(0),  // Giả sử MaChucNang là kiểu string
                        TenChucNang = reader.GetString(1)
                    };
                    danhSachChucNang.Add(chucNang);
                }
            }

            return danhSachChucNang;
        }

        public List<ChucNangDTO> LayDanhSachChucNangTheoTaiKhoan(string maTaiKhoan)
        {
            List<ChucNangDTO> danhSach = new List<ChucNangDTO>();

            string query = @"
        SELECT c.MaChucNang, c.TenChucNang
        FROM PhanQuyenChucNang pq
        JOIN ChucNang c ON pq.MaChucNang = c.MaChucNang
        WHERE pq.MaTaiKhoan = @maTaiKhoan";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@maTaiKhoan", maTaiKhoan);
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    ChucNangDTO chucNang = new ChucNangDTO
                    {
                        MaChucNang = reader.GetString(0),
                        TenChucNang = reader.GetString(1)
                    };
                    danhSach.Add(chucNang);
                }
            }

            return danhSach;
        }

    }
}
