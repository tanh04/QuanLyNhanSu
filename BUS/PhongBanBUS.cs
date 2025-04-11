using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;

namespace QuanLyNhanSu
{
    public class PhongBanBus
    {
        private PhongBanDAO dao = new PhongBanDAO();
        private static string connectionString = "Data Source=LAPTOP-EI5CLIKE;Initial Catalog=QuanLyNhanSu;Integrated Security=True";

        public DataTable GetAllPhongBan()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString)) // Using the correct connection string
            {
                conn.Open();
                string query = @"SELECT MaPhongBan, TenPhongBan FROM PhongBan";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.Fill(dt);
            }

            return dt;
        }
        public bool IsMaPhongBanExists(string maPhongBan)
        {
            return dao.CheckPhongBanExists(maPhongBan);
        }

        public bool AddPhongBan(PhongBanDTO pb)
        {
            return dao.AddPhongBan(pb);
        }

        public bool UpdatePhongBan(PhongBanDTO pb, string maCu)
        {
            return dao.UpdatePhongBan(pb, maCu);
        }

        public bool DeletePhongBan(string MaPhongBan)
        {
            return dao.DeletePhongBan(MaPhongBan);
        }

        public DataTable SearchPhongBan(string keyword)
        {
            return dao.SearchPhongBan(keyword);
        }
    }
}
