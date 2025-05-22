using System;
using System.Collections.Generic;
using System.Data;

namespace QuanLyNhanSu
{
    public class NhanVienBUS
    {
        private NhanVienDAO dao = new NhanVienDAO();
        public bool IsMaNhanVienExists(string maNV)
        {
            return dao.IsMaNhanVienExists(maNV);
        }

        public DataTable GetAllNhanVien()
        {
            return dao.GetAllNhanVien(); // Call the DAO to get data as DataTable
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
            return dao.GetDanhSachPhongBan();
        }

        public DataTable GetDanhSachChucVu()
        {
            return dao.GetDanhSachChucVu();
        }

        public DataTable GetDanhSachTrinhDo()
        {
            return dao.GetDanhSachTrinhDo();
        }

        public DataTable GetDanhSachHopDong()
        {
            return dao.GetDanhSachHopDong();
        }

        public DataTable GetDanhSachBaoHiem()
        {
            return dao.GetDanhSachBaoHiem();
        }

        ///KẾ TOÁN
        public static DataTable LayTatCaNhanVien()
        {
            return NhanVienDAO.LayTatCaNhanVien();
        }
        public static List<NhanVienDTO> LayTatCa()
        {
            return NhanVienDAO.LayTatCa();
        }

        public static NhanVienDTO LayThongTin(string maNV)
        {
            return NhanVienDAO.LayTheoMa(maNV);
        }
        public static bool KiemTraTonTaiMaNhanVien(string maNV)
        {
            return NhanVienDAO.KiemTraTonTaiMaNhanVien(maNV);
        }
    }
}
