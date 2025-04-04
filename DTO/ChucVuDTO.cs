using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhanSu
{
    public class ChucVuDTO
    {
        public string MaChucVu { get; set; }
        public string TenChucVu { get; set; }

        public ChucVuDTO() { }

        public ChucVuDTO(string maChucVu, string tenChucVu)
        {
            MaChucVu = maChucVu;
            TenChucVu = tenChucVu;
        }
    }

}
