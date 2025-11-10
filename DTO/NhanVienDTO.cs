using System;

namespace QuanLyNhanSu
{
    /// <summary>
    /// Data Transfer Object cho bảng NhanVien
    /// </summary>
    public class NhanVienDTO
    {
        public string MaNhanVien { get; set; }
        public string HoTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
        public string DiaChi { get; set; }
        public string CCCD { get; set; }
        public DateTime? NgayVaoLam { get; set; }
        public string MaHopDong { get; set; }
        public string MaPhongBan { get; set; }
        public string MaChucVu { get; set; }
        public string MaTrinhDo { get; set; }
        public string MaBaoHiem { get; set; }
        public string MaTaiKhoan { get; set; }
        public byte[] AnhNhanVien { get; set; }
        public string TenFileAnh { get; set; }
        public bool? ConLam { get; set; } = true;

        // Navigation properties (không map vào database)
        public string TenChucVu { get; set; }
        public string TenPhongBan { get; set; }
        public string TenTrinhDo { get; set; }

        public int Tuoi
        {
            get
            {
                var today = DateTime.Today;
                var age = today.Year - NgaySinh.Year;
                if (NgaySinh > today.AddYears(-age)) age--;
                return age;
            }
        }

        public string TrangThai
        {
            get
            {
                return ConLam == true ? "Đang làm việc" : "Đã nghỉ việc";
            }
        }
    }
}
