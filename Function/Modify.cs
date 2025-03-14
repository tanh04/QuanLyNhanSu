using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data.Common;

namespace QuanLyNhanSu
{
    class Modify
    {
        public Modify()
        {
        }

        SqlCommand sqlCommand; //dùng để thực thi các câu lệnh insert, update, delete,...
        SqlDataReader dataReader; //dùng để đọc dũ liệu trong bảng
        public List<TaiKhoan> TaiKhoans(string query)
        {
            List<TaiKhoan> taiKhoans = new List<TaiKhoan>(); //dùng để check tài khoản
            //using - chỉ thực thi trong ngoặc, thực thi xong rồi xóa hết đối tượng trong ngoặc
            using (SqlConnection sqlConnection = Connection.GetSqlConnection())
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);
                dataReader = sqlCommand.ExecuteReader();
                while(dataReader.Read())
                {
                    taiKhoans.Add(new TaiKhoan(dataReader.GetString(1), dataReader.GetString(2)));
                }

                sqlConnection.Close();

            }

            return taiKhoans;
        }
        public void Command(string query) //dùng để đăng ký tài khoản
        {
            using (SqlConnection sqlConnection = Connection.GetSqlConnection())
            {
                sqlConnection.Open();
                sqlCommand = new SqlCommand(query, sqlConnection);
                sqlCommand.ExecuteNonQuery(); //dùng để thực thi câu truy vấn
                sqlConnection.Close();
            }
        }
    }
}
