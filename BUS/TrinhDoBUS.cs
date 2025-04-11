using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;

namespace QuanLyNhanSu
{
    public class TrinhDoBus
    {
        private TrinhDoDAO dao = new TrinhDoDAO();
        private static string connectionString = "Data Source=LAPTOP-EI5CLIKE;Initial Catalog=QuanLyNhanSu;Integrated Security=True";

        public DataTable GetAllTrinhDo()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT MaTrinhDo, TenTrinhDo FROM TrinhDo";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.Fill(dt);
            }

            return dt;
        }
        public bool IsMaTrinhDoExists(string maTrinhDo)
        {
            return dao.CheckMaTrinhDoExists(maTrinhDo); // Hàm trong DAL kiểm tra tồn tại
        }

        public bool AddTrinhDo(TrinhDoDTO td)
        {
            return dao.AddTrinhDo(td);
        }

        public bool UpdateTrinhDo(TrinhDoDTO td, string maCu)
        {
            return dao.UpdateTrinhDo(td, maCu);
        }

        public bool DeleteTrinhDo(string MaTrinhDo)
        {
            return dao.DeleteTrinhDo(MaTrinhDo);
        }

        public DataTable SearchTrinhDo(string keyword)
        {
            return dao.SearchTrinhDo(keyword);
        }
    }
}
