using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhanSu

{
    public class ChamCongDTO
    {
        public string MaChamCong { get; set; }
        public string MaNhanVien { get; set; }
        public DateTime Ngay { get; set; }
        public string GhiChu { get; set; }
        public float GioTangCa { get; set; }
        public float GioVao { get; set; }
        public float GioRa { get; set; }
        public float TongGioLam { get; set; }
        public string TrangThai { get; set; }
    }
}
