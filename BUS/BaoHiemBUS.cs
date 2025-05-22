using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;

namespace QuanLyNhanSu
{
    public class BaoHiemBus
    {
        private static BaoHiemDAO dao = new BaoHiemDAO();


        private static string connectionString = "Data Source=LAPTOP-EI5CLIKE;Initial Catalog=QuanLyNhanSu;Integrated Security=True";
       
        public DataTable GetAllBaoHiem()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT MaBaoHiem, TenBaoHiem, MucDongBaoHiem, NgayBatDau, NgayKetThuc, TrangThai, MaNhanVien  FROM BaoHiem";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.Fill(dt);
            }

            return dt;
        }
        public bool IsMaBaoHiemExists(string maBaoHiem)
        {
            return dao.CheckMaBaoHiemExists(maBaoHiem); // Hàm trong DAL kiểm tra tồn tại
        }


        public bool AddBaoHiem(BaoHiemDTO bh)
        {
            return dao.AddBaoHiem(bh);
        }

        public bool UpdateBaoHiem(BaoHiemDTO bh, string maCu)
        {
            return dao.UpdateBaoHiem(bh, maCu);
        }


        public bool DeleteBaoHiem(string MaBaoHiem)
        {
            return dao.DeleteBaoHiem(MaBaoHiem);
        }

        public DataTable SearchBaoHiem(string keyword)
        {
            return dao.SearchBaoHiem(keyword);
        }
        //Tính lương
        public static decimal TinhTienBaoHiemNhanVien(string maNhanVien)
        {
            return BaoHiemDAO.TinhTienBaoHiemNhanVien(maNhanVien); // GỌI ĐÚNG CÁCH
        }

    }
}
