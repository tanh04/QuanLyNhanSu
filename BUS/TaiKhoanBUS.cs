using System.Collections.Generic;

namespace QuanLyNhanSu
{
    public class TaiKhoanBUS
    {
        private TaiKhoanDAO taiKhoanDAO = new TaiKhoanDAO();

        public TaiKhoanDTO DangNhap(string tenTaiKhoan, string matKhau)
        {
            return taiKhoanDAO.KiemTraDangNhap(tenTaiKhoan, matKhau);
        }
        // Phương thức lấy danh sách chức năng của tài khoản
        public List<string> LayDanhSachChucNangTheoTaiKhoan(string maTaiKhoan)
        {
            return taiKhoanDAO.LayDanhSachChucNangTheoTaiKhoan(maTaiKhoan);  // Gọi phương thức DAO
        }
    }
}
