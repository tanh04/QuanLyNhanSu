using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;

namespace QuanLyNhanSu
{
    public class NhanVienBUS
    {
        private static string connectionString = @"Data Source=LAPTOP-EI5CLIKE;Initial Catalog=QuanLyNhanSu;Integrated Security=True";
        private NhanVienDAO dao = new NhanVienDAO();

        public DataTable GetAllNhanVien()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
            SELECT
                NhanVien.MaNhanVien AS 'MaNhanVien',
                NhanVien.HoTen AS 'HoTen',
                NhanVien.CCCD AS 'CCCD',
                NhanVien.NgayVaoLam AS 'NgayVaoLam',
                NhanVien.MaHopDong AS 'MaHopDong',
                NhanVien.ConLam AS 'ConLam',
                NhanVien.AnhNhanVien AS 'AnhNhanVien',
                NhanVien.NgaySinh AS 'NgaySinh',
                NhanVien.GioiTinh AS 'GioiTinh',
                NhanVien.SoDienThoai AS 'SoDienThoai',
                NhanVien.Email AS 'Email',
                NhanVien.DiaChi AS 'DiaChi',
                NhanVien.MaPhongBan AS 'MaPhongBan',
                PhongBan.TenPhongBan AS 'PhongBan',
                NhanVien.MaChucVu AS 'MaChucVu',
                ChucVu.TenChucVu AS 'ChucVu',
                NhanVien.MaTrinhDo AS 'MaTrinhDo',
                NhanVien.MaBaoHiem AS 'MaBaoHiem'
            FROM
                NhanVien
            LEFT JOIN PhongBan ON NhanVien.MaPhongBan = PhongBan.MaPhongBan
            LEFT JOIN ChucVu ON NhanVien.MaChucVu = ChucVu.MaChucVu
        ";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.Fill(dt);
            }

            return dt;
        }


        public bool AddNhanVien(NhanVienDTO nv)
        {
            return dao.AddNhanVien(nv);
        }
        public bool UpdateNhanVien(NhanVienDTO nv)
        {
            return dao.UpdateNhanVien(nv);
        }
        public bool DeleteNhanVien(string MaNhanVien)
        {
            return dao.DeleteNhanVien(MaNhanVien);
        }
        public DataTable TimKiemNhanVien(string keyword)
        {
            return dao.TimKiemNhanVien(keyword);
        }


        // Các phương thức lấy dữ liệu cho ComboBox
        public DataTable GetDanhSachPhongBan()
        {
            NhanVienDAO dao = new NhanVienDAO();
            return dao.GetDanhSachPhongBan();
        }

        public DataTable GetDanhSachChucVu()
        {
            NhanVienDAO dao = new NhanVienDAO();
            return dao.GetDanhSachChucVu();
        }

        public DataTable GetDanhSachTrinhDo()
        {
            NhanVienDAO dao = new NhanVienDAO();
            return dao.GetDanhSachTrinhDo();
        }

        public DataTable GetDanhSachHopDong()
        {
            NhanVienDAO dao = new NhanVienDAO();
            return dao.GetDanhSachHopDong();
        }

        public DataTable GetDanhSachBaoHiem()
        {
            NhanVienDAO dao = new NhanVienDAO();
            return dao.GetDanhSachBaoHiem();
        }

        ///KẾ TOÁN
        public static DataTable LayTatCaNhanVien()
        {
            return NhanVienDAO.LayTatCaNhanVien();
        }

    }
}
