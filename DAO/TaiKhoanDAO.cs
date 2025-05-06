using System;
using System.Collections.Generic;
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
        public List<TaiKhoanDTO> LayDanhSachTaiKhoan()
        {
            List<TaiKhoanDTO> danhSach = new List<TaiKhoanDTO>();
            string query = "SELECT TenTaiKhoan, MatKhau, MaVaiTro, MaNhanVien, MaTaiKhoan FROM TaiKhoan";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            TaiKhoanDTO tk = new TaiKhoanDTO
                            {
                                TenTaiKhoan = reader["TenTaiKhoan"].ToString(),
                                MatKhau = reader["MatKhau"].ToString(),
                                MaVaiTro = reader["MaVaiTro"].ToString(),
                                MaNhanVien = reader["MaNhanVien"].ToString(),
                                MaTaiKhoan = reader["MaTaiKhoan"].ToString()
                            };
                            danhSach.Add(tk);
                        }
                    }
                }
            }

            return danhSach;
        }
        // Phương thức lấy danh sách chức năng của tài khoản
        public List<string> LayDanhSachChucNangTheoTaiKhoan(string maTaiKhoan)
        {
            string query = "SELECT CN.TenChucNang FROM ChucNang CN " +
               "JOIN PhanQuyenChucNang PQ ON CN.MaChucNang = PQ.MaChucNang " +
               "WHERE PQ.MaTaiKhoan = @MaTaiKhoan";

            List<string> chucNangList = new List<string>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaTaiKhoan", maTaiKhoan);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    chucNangList.Add(reader["TenChucNang"].ToString());
                }
            }

            return chucNangList;
        }
    }
}
