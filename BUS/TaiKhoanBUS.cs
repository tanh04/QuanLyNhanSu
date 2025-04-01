namespace QuanLyNhanSu
{
    public class TaiKhoanBUS
    {
        private TaiKhoanDAO taiKhoanDAO;

        public TaiKhoanBUS()
        {
            taiKhoanDAO = new TaiKhoanDAO();
        }

        // Kiểm tra đăng nhập và trả về thông tin tài khoản với vai trò
        public TaiKhoanDTO KiemTraDangNhap(string tenTaiKhoan, string matKhau)
        {
            return taiKhoanDAO.KiemTraDangNhap(tenTaiKhoan, matKhau);
        }

        // Lấy mật khẩu theo tên tài khoản
        public string LayMatKhauTheoTenTaiKhoan(string tenTaiKhoan)
        {
            return taiKhoanDAO.LayMatKhauTheoTenTaiKhoan(tenTaiKhoan);
        }

        // Lấy tên vai trò từ MaVaiTro
        public string LayTenVaiTro(string maVaiTro)
        {
            return taiKhoanDAO.LayTenVaiTro(maVaiTro);
        }
    }
}
