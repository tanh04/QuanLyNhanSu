using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhanSu
{
    public class TinhLuongDTO
    {
        public string MaTinhLuong { get; set; }
        public string MaNhanVien { get; set; }
        public string TenNhanVien { get; set; }       // Lấy từ bảng NhanVien
        public string MaChucVu { get; set; }
        public string TenChucVu { get; set; }         // Lấy từ bảng ChucVu
        public decimal LuongCoBan { get; set; }
        public decimal PhuCap { get; set; }
        public decimal TongLuong { get; set; }
        public int Thang { get; set; }
        public int Nam { get; set; }
        public string MaHopDong { get; set; }
        public DateTime NgayTinhLuong { get; set; }
        public string MaThuong { get; set; }
        public string MaPhat { get; set; }
        public string MaBaoHiem { get; set; }
    }

}
