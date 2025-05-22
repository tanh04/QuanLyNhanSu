using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhanSu
{
    public static class QuyenHelper
    {
        private static string connectionString = @"Data Source=LAPTOP-EI5CLIKE;Initial Catalog=QuanLyNhanSu;Integrated Security=True";

        public static bool CoQuyen(string maTaiKhoan, string maChucNang)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM PhanQuyenChucNang WHERE MaTaiKhoan = @MaTK AND MaChucNang = @MaCN";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MaTK", maTaiKhoan);
                cmd.Parameters.AddWithValue("@MaCN", maChucNang);

                conn.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
    }
}
