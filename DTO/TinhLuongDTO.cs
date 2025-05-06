using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhanSu
{
    public class TinhLuongDTO
    {
        public int MaTinhLuong { get; set; }
        public string MaNhanVien { get; set; }
        public string MaChucVu { get; set; }
        public string ChucVu { get; set; }
        public decimal LuongCoBan { get; set; }
        public int Thang { get; set; }
        public int Nam { get; set; }
        public decimal Thuong { get; set; } = 0;
        public decimal Phat { get; set; } = 0;
        public decimal TongLuong { get; set; }
        public DateTime NgayTinhLuong { get; set; }
    }


}
