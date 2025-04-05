namespace QuanLyNhanSu
{
    public class TaiKhoanBUS
    {
        private TaiKhoanDAO taiKhoanDAO = new TaiKhoanDAO();

        public TaiKhoanDTO DangNhap(string tenTaiKhoan, string matKhau)
        {
            return taiKhoanDAO.KiemTraDangNhap(tenTaiKhoan, matKhau);
        }
    }
}
