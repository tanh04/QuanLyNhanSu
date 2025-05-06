using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhanSu
{
    public class NhanVienDTO
    {
        public string CCCD { get; set; }
        public DateTime NgayVaoLam { get; set; }
        public string MaHopDong { get; set; }
        public byte[] AnhNhanVien { get; set; }
        public string TenFileAnh { get; set; } // nếu bạn chưa có

        public string MaNhanVien { get; set; }
        public string HoTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public string SoDienThoai { get; set; }
        public string Email { get; set; }
        public string DiaChi { get; set; }
        public string MaPhongBan { get; set; }
        public string MaChucVu { get; set; }
        public string MaTrinhDo { get; set; }
        public string MaBaoHiem { get; set; }
        public string MaTaiKhoan { get; set; }
        public string TenChucVu { get; set; }
    }

}
