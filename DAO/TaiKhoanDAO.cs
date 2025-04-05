using System;
using System.Data.SqlClient;

namespace QuanLyNhanSu
{
    public class TaiKhoanDAO
    {
        private string connectionString = @"Data Source=LAPTOP-EI5CLIKE;Initial Catalog=QuanLyNhanSu;Integrated Security=True";

        // Kiểm tra đăng nhập
        public TaiKhoanDTO KiemTraDangNhap(string tenTaiKhoan, string matKhau)
        {
            string query = "SELECT * FROM TaiKhoan WHERE TenTaiKhoan = @TenTaiKhoan AND MatKhau = @MatKhau";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TenTaiKhoan", tenTaiKhoan);
                    cmd.Parameters.AddWithValue("@MatKhau", matKhau); // Không mã hóa nữa

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new TaiKhoanDTO
                            {
                                MaTaiKhoan = reader["MaTaiKhoan"].ToString(),
                                TenTaiKhoan = reader["TenTaiKhoan"].ToString(),
                                MatKhau = reader["MatKhau"].ToString(),
                                MaVaiTro = reader["MaVaiTro"].ToString(),
                                MaNhanVien = reader["MaNhanVien"].ToString()
                            };
                        }
                    }
                }
            }
            return null; // Đăng nhập thất bại
        }

    }
}
