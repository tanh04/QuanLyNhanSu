using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace QuanLyNhanSu
{
    public class RoleDAO
    {
        private SqlCommand sqlCommand;
        private SqlDataReader dataReader;

        // Lấy danh sách các vai trò cố định
        public List<RoleDTO> LayDanhSachQuyen()
        {
            List<RoleDTO> danhSachQuyen = new List<RoleDTO>();
            using (SqlConnection sqlConnection = Connection.GetSqlConnection())
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand("SELECT * FROM Role", sqlConnection);
                dataReader = sqlCommand.ExecuteReader();
                while (dataReader.Read())
                {
                    danhSachQuyen.Add(new RoleDTO(
                        dataReader.GetString(0), // MaVaiTro
                        dataReader.GetString(1)  // TenVaiTro
                    ));
                }
                sqlConnection.Close();
            }
            return danhSachQuyen;
        }

        // Không cho phép thêm vai trò mới
        public void ThemQuyen(string maVaiTro, string tenVaiTro)
        {
            throw new InvalidOperationException("Không thể thêm vai trò mới, các vai trò đã được cố định.");
        }
    }
}
