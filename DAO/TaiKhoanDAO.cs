using System;
using System.Data.SqlClient;

namespace QuanLyNhanSu
{
    public class TaiKhoanDAO
    {
        private SqlCommand sqlCommand;
        private SqlDataReader dataReader;

        // Lấy thông tin tài khoản, mật khẩu và vai trò
        public TaiKhoanDTO KiemTraDangNhap(string tenTaiKhoan, string matKhau)
        {
            string query = $"SELECT TenTaiKhoan, MatKhau, MaVaiTro, Email FROM TaiKhoan WHERE TenTaiKhoan = '{tenTaiKhoan}' AND MatKhau = '{matKhau}'";
            using (SqlConnection sqlConnection = Connection.GetSqlConnection())
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);
                dataReader = sqlCommand.ExecuteReader();

                if (dataReader.HasRows) // Kiểm tra có bản ghi nào được trả về hay không
                {
                    dataReader.Read(); // Chỉ đọc dữ liệu nếu có kết quả
                    return new TaiKhoanDTO(
                        dataReader.GetString(0), // Cột TenTaiKhoan, vị trí 0
                        dataReader.GetString(1), // Cột MatKhau, vị trí 1
                        dataReader.GetString(2), // Cột MaVaiTro, vị trí 2 (Kiểu string)
                        dataReader.GetString(3)  // Cột Email, vị trí 3
                    );
                }
                return null; // Không tìm thấy tài khoản
            }
        }

        // Lấy mật khẩu theo tên tài khoản
        public string LayMatKhauTheoTenTaiKhoan(string tenTaiKhoan)
        {
            string query = $"SELECT MatKhau FROM TaiKhoan WHERE TenTaiKhoan = '{tenTaiKhoan}'";
            using (SqlConnection sqlConnection = Connection.GetSqlConnection())
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);
                dataReader = sqlCommand.ExecuteReader();
                if (dataReader.HasRows) // Kiểm tra có bản ghi nào được trả về hay không
                {
                    dataReader.Read(); // Chỉ đọc dữ liệu nếu có kết quả
                    return dataReader.GetString(0); // Trả về mật khẩu từ cột MatKhau
                }
                return null; // Nếu không tìm thấy tên tài khoản
            }
        }

        // Lấy mật khẩu theo email
        public string LayMatKhauTheoEmail(string email)
        {
            string query = $"SELECT MatKhau FROM TaiKhoan WHERE Email = '{email}'";
            using (SqlConnection sqlConnection = Connection.GetSqlConnection())
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);
                dataReader = sqlCommand.ExecuteReader();
                if (dataReader.HasRows) // Kiểm tra có bản ghi nào được trả về hay không
                {
                    dataReader.Read(); // Chỉ đọc dữ liệu nếu có kết quả
                    return dataReader.GetString(0); // Trả về mật khẩu từ cột MatKhau
                }
                return null; // Nếu không tìm thấy email
            }
        }

        // Lấy thông tin vai trò từ bảng VaiTro
        public string LayTenVaiTro(string maVaiTro)
        {
            string query = $"SELECT TenVaiTro FROM VaiTro WHERE MaVaiTro = '{maVaiTro}'";
            using (SqlConnection sqlConnection = Connection.GetSqlConnection())
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);
                dataReader = sqlCommand.ExecuteReader();
                if (dataReader.HasRows) // Kiểm tra có bản ghi nào được trả về hay không
                {
                    dataReader.Read(); // Chỉ đọc dữ liệu nếu có kết quả
                    return dataReader.GetString(0); // Trả về tên vai trò từ bảng VaiTro
                }
                return null; // Nếu không tìm thấy vai trò
            }
        }
    }
}
