using System;

namespace QuanLyNhanSu
{
    public class HopDongDTO
    {
        public string MaHopDong { get; set; }
        public string MaNhanVien { get; set; }
        public string TenHopDong { get; set; }
        public decimal LuongCoBan { get; set; }
        public decimal PhuCap { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
    }
}
