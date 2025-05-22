using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;

namespace QuanLyNhanSu
{
    public class HopDongBus
    {
        private HopDongDAO dao = new HopDongDAO();
        private static string connectionString = Connection.connectionString;
        public DataTable GetAllHopDong()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT MaHopDong, TenHopDong, LuongCoBan, PhuCap, MaNhanVien FROM HopDong";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.Fill(dt);
            }

            return dt;
        }
        public bool IsMaHopDongExists(string maHopDong)
        {
            return dao.CheckMaHopDongExists(maHopDong); // Hàm trong DAL kiểm tra tồn tại
        }
        public bool AddHopDong(HopDongDTO hd)
        {
            return dao.AddHopDong(hd);
        }
        public bool IsNhanVienDaCoHopDong(string maNhanVien)
        {
            return dao.IsNhanVienDaCoHopDong(maNhanVien);
        }

        public bool UpdateHopDong(HopDongDTO hd, string maCu)
        {
            return dao.UpdateHopDong(hd, maCu);
        }

        public bool DeleteHopDong(string MaHopDong)
        {
            return dao.DeleteHopDong(MaHopDong);
        }

        public DataTable SearchHopDong(string keyword)
        {
            return dao.SearchHopDong(keyword);
        }
    }
}
