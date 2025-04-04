using System;

namespace QuanLyNhanSu
{
    public class BaoHiemDTO
    {
        public string MaBaoHiem { get; set; }
        public string TenBaoHiem { get; set; }
        public decimal MucDongBaoHiem { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public string TrangThai { get; set; } // This will store "ConHan" or "HetHan"
    }
}
