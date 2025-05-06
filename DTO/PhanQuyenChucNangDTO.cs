using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyNhanSu
{
    public class PhanQuyenChucNangDTO
    {
        public string MaTaiKhoan { get; set; }
        public string MaChucNang { get; set; }

        public PhanQuyenChucNangDTO() { }

        public PhanQuyenChucNangDTO(string maTK, string maCN)
        {
            MaTaiKhoan = maTK;
            MaChucNang = maCN;
        }
    }
}