using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;

namespace QuanLyNhanSu
{
    public class chucVuBus
    {
        private ChucVuDAO dao = new ChucVuDAO();
        private static string connectionString = "Data Source=LAPTOP-EI5CLIKE;Initial Catalog=QuanLyNhanSu;Integrated Security=True";

        public DataTable GetAllChucVu()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString)) // Using the correct connection string
            {
                conn.Open();
                string query = @"SELECT MaChucVu, TenChucVu FROM ChucVu";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.Fill(dt);
            }

            return dt;
        }

        public bool AddChucVu(ChucVuDTO cv)
        {
            return dao.AddChucVu(cv);

        }
        public bool UpdateChucVu(ChucVuDTO cv)
        {
            return dao.UpdateChucVu(cv);
        }
        public bool DeleteChucVu(string MaChucVu)
        {
            return dao.DeleteChucVu(MaChucVu);
        }
        public DataTable SearchChucVu(string keyword)
        {
            return dao.SearchChucVu(keyword);
        }
    }
}
