using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace QuanLyNhanSu
{
    public class PhanQuyenChucNangDAO
    {
        private static string connectionString = Connection.ConnectionString;
        //Phân quyền chức năng
        public List<string> LayDanhSachQuyenTheoTaiKhoan(string maTaiKhoan)
        {
            List<string> ds = new List<string>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT MaChucNang FROM PhanQuyenChucNang WHERE MaTaiKhoan = @ma", conn))
            {
                cmd.Parameters.AddWithValue("@ma", maTaiKhoan);
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                    ds.Add(reader.GetString(0));
            }
            return ds;
        }
        //Vô hiệu hóa quyền
        public List<string> LayDanhSachQuyenTheoVaiTro(string maVaiTro)
        {
            List<string> ds = new List<string>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT MaChucNang FROM PhanQuyenChucNang WHERE MaVaiTro = @ma", conn))
            {
                cmd.Parameters.AddWithValue("@ma", maVaiTro);
                conn.Open();
                var reader = cmd.ExecuteReader();
                while (reader.Read())
                    ds.Add(reader.GetString(0));
            }
            return ds;
        }

        public void ThemQuyen(string maTaiKhoan, string maChucNang, string maVaiTro)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("INSERT INTO PhanQuyenChucNang (MaTaiKhoan, MaChucNang, MaVaiTro) VALUES (@maTK, @maCN, @maVT)", conn))
            {
                cmd.Parameters.AddWithValue("@maTK", maTaiKhoan);
                cmd.Parameters.AddWithValue("@maCN", maChucNang);
                cmd.Parameters.AddWithValue("@maVT", maVaiTro);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void XoaQuyen(string maTaiKhoan, string maChucNang, string maVaiTro)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("DELETE FROM PhanQuyenChucNang WHERE MaTaiKhoan = @maTK AND MaChucNang = @maCN AND MaVaiTro = @maVT", conn))
            {
                cmd.Parameters.AddWithValue("@maTK", maTaiKhoan);
                cmd.Parameters.AddWithValue("@maCN", maChucNang);
                cmd.Parameters.AddWithValue("@maVT", maVaiTro);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
