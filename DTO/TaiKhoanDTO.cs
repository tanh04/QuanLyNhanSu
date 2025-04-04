namespace QuanLyNhanSu
{
    public class TaiKhoanDTO
    {
        private string tenTaiKhoan;
        private string matKhau;
        public string TenTaiKhoan { get; set; }
        public string MatKhau { get; set; }
        public string MaVaiTro { get; set; }  // Thêm MaVaiTro để lưu thông tin về vai trò

        public TaiKhoanDTO(string tenTaiKhoan, string matKhau, string maVaiTro, string v)
        {
            TenTaiKhoan = tenTaiKhoan;
            MatKhau = matKhau;
            MaVaiTro = maVaiTro;
        }
    }
}
