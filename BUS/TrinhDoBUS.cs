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

        public bool AddTrinhDo(TrinhDoDTO td)
        {
            return dao.AddTrinhDo(td);
        }

        public bool UpdateTrinhDo(TrinhDoDTO td)
        {
            return dao.UpdateTrinhDo(td);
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
