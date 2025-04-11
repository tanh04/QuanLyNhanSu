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

        public string LayMatKhauTheoEmail(string email)
        {
            string matKhau = null;

            string query = @"
        SELECT tk.MatKhau 
        FROM TaiKhoan tk
        JOIN NhanVien nv ON tk.MaNhanVien = nv.MaNhanVien
        WHERE nv.Email = @Email";

            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Email", email);
                conn.Open();

                object result = cmd.ExecuteScalar();
                if (result != null)
                    matKhau = result.ToString();
            }

            return matKhau;
        }


    }
}
