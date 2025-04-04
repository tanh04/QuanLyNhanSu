using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhanSu
{
    public class PhongBanDTO  // Thêm 'public' để có thể truy cập từ nơi khác
    {
        public string MaPhongBan { get; set; }
        public string TenPhongBan { get; set; }

        public PhongBanDTO() { }

        public PhongBanDTO(string maPhongBan, string tenPhongBan)
        {
            MaPhongBan = maPhongBan;
            TenPhongBan = tenPhongBan;
        }
    }
}
